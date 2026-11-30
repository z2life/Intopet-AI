using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Intopet.Api.DTOs;
using Intopet.Api.Models;
using Microsoft.Extensions.Options;

namespace Intopet.Api.Services;

public class Judge0CodeRunner : ICodeRunnerService
{
    private static readonly IReadOnlyDictionary<string, int> LanguageIds =
        new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["python"] = 100,
            ["javascript"] = 102,
            ["java"] = 91,
            ["cpp"] = 105
        };

    private const int MaxResultCharacters = 12000;
    private readonly HttpClient _http;
    private readonly CodeRunnerOptions _options;

    public Judge0CodeRunner(HttpClient http, IOptions<CodeRunnerOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    public async Task<CodeRunResponseDto> RunAsync(CodeRunRequestDto request, CancellationToken cancellationToken)
    {
        if (!LanguageIds.TryGetValue(request.Language, out var languageId))
            throw new ArgumentException("The selected programming language is not supported.", nameof(request));
        if (!Uri.TryCreate(_options.BaseUrl, UriKind.Absolute, out var baseUri) ||
            baseUri.Scheme is not ("https" or "http"))
            throw new InvalidOperationException("The code runner URL is invalid.");

        using var submit = new HttpRequestMessage(
            HttpMethod.Post,
            $"{baseUri.ToString().TrimEnd('/')}/submissions?base64_encoded=false&wait=false")
        {
            Content = JsonContent.Create(new
            {
                source_code = request.SourceCode,
                language_id = languageId,
                stdin = request.Stdin,
                cpu_time_limit = 2,
                wall_time_limit = 10,
                memory_limit = 128000,
                max_file_size = 1024,
                enable_network = false
            })
        };
        AddApiKey(submit);

        using var submitResponse = await _http.SendAsync(submit, cancellationToken);
        if (!submitResponse.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"The code runner rejected the submission ({(int)submitResponse.StatusCode}).",
                null,
                submitResponse.StatusCode);

        var created = await ReadJsonAsync<SubmissionCreated>(submitResponse, cancellationToken);
        if (string.IsNullOrWhiteSpace(created.Token))
            throw new InvalidOperationException("The code runner did not return a submission token.");

        var fields = Uri.EscapeDataString("stdout,stderr,compile_output,message,status,time,memory");
        var resultUrl = $"{baseUri.ToString().TrimEnd('/')}/submissions/{Uri.EscapeDataString(created.Token)}?base64_encoded=false&fields={fields}";
        var attempts = Math.Clamp(_options.PollAttempts, 1, 30);
        var delay = TimeSpan.FromMilliseconds(Math.Clamp(_options.PollIntervalMilliseconds, 250, 3000));

        for (var attempt = 0; attempt < attempts; attempt++)
        {
            await Task.Delay(delay, cancellationToken);
            using var poll = new HttpRequestMessage(HttpMethod.Get, resultUrl);
            AddApiKey(poll);
            using var response = await _http.SendAsync(poll, cancellationToken);
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(
                    $"The code runner could not return the result ({(int)response.StatusCode}).",
                    null,
                    response.StatusCode);

            var result = await ReadJsonAsync<SubmissionResult>(response, cancellationToken);
            if (result.Status is null)
                throw new InvalidOperationException("The code runner returned an invalid result.");
            if (result.Status.Id > 2)
            {
                return new CodeRunResponseDto(
                    result.Status.Description,
                    Truncate(result.Stdout),
                    Truncate(result.Stderr),
                    Truncate(result.CompileOutput),
                    Truncate(result.Message),
                    result.Time,
                    result.Memory);
            }
        }

        return new CodeRunResponseDto(
            "Queued",
            null,
            null,
            null,
            "The submission is still queued. Please run it again in a moment.",
            null,
            null);
    }

    private void AddApiKey(HttpRequestMessage request)
    {
        if (!string.IsNullOrWhiteSpace(_options.ApiKey))
            request.Headers.TryAddWithoutValidation("X-Auth-Token", _options.ApiKey);
    }

    private static async Task<T> ReadJsonAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken)
                   ?? throw new InvalidOperationException("The code runner returned an empty response.");
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("The code runner returned an invalid response.", ex);
        }
    }

    private static string? Truncate(string? value) =>
        value is { Length: > MaxResultCharacters } ? value[..MaxResultCharacters] : value;

    private sealed class SubmissionCreated
    {
        [JsonPropertyName("token")]
        public string Token { get; init; } = string.Empty;
    }

    private sealed class SubmissionResult
    {
        [JsonPropertyName("stdout")]
        public string? Stdout { get; init; }

        [JsonPropertyName("stderr")]
        public string? Stderr { get; init; }

        [JsonPropertyName("compile_output")]
        public string? CompileOutput { get; init; }

        [JsonPropertyName("message")]
        public string? Message { get; init; }

        [JsonPropertyName("time")]
        public double? Time { get; init; }

        [JsonPropertyName("memory")]
        public int? Memory { get; init; }

        [JsonPropertyName("status")]
        public SubmissionStatus? Status { get; init; }
    }

    private sealed class SubmissionStatus
    {
        [JsonPropertyName("id")]
        public int Id { get; init; }

        [JsonPropertyName("description")]
        public string Description { get; init; } = string.Empty;
    }
}
