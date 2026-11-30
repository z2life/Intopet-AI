using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Intopet.Api.DTOs;
using Intopet.Api.Models;
using Microsoft.Extensions.Options;

namespace Intopet.Api.Services;

public sealed class TavilySearchService : IWebSearchService
{
    private readonly HttpClient _http;
    private readonly SearchOptions _options;

    public TavilySearchService(HttpClient http, IOptions<SearchOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<WebSourceDto>> SearchAsync(string query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
            throw new SearchNotConfiguredException();
        if (!Uri.TryCreate(_options.Endpoint, UriKind.Absolute, out var endpoint) ||
            endpoint.Scheme != Uri.UriSchemeHttps)
            throw new InvalidOperationException("The web search endpoint must use HTTPS.");

        using var response = await _http.PostAsJsonAsync(endpoint, new
        {
            api_key = _options.ApiKey,
            query,
            search_depth = "basic",
            max_results = Math.Clamp(_options.MaxResults, 1, 8),
            include_answer = false
        }, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"The web search provider returned {(int)response.StatusCode}.",
                null,
                response.StatusCode);

        TavilyResponse? data;
        try
        {
            data = await response.Content.ReadFromJsonAsync<TavilyResponse>(cancellationToken: cancellationToken);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("The web search provider returned invalid data.", ex);
        }

        return (data?.Results ?? [])
            .Where(item => !string.IsNullOrWhiteSpace(item.Title) &&
                           !string.IsNullOrWhiteSpace(item.Content) &&
                           Uri.TryCreate(item.Url, UriKind.Absolute, out var url) &&
                           url.Scheme is "https" or "http")
            .Take(Math.Clamp(_options.MaxResults, 1, 8))
            .Select(item => new WebSourceDto(
                item.Title!.Trim(),
                item.Url!,
                item.Content!.Trim().Length > 1800 ? item.Content.Trim()[..1800] : item.Content.Trim()))
            .ToArray();
    }

    private sealed class TavilyResponse
    {
        [JsonPropertyName("results")]
        public List<TavilyResult>? Results { get; init; }
    }

    private sealed class TavilyResult
    {
        [JsonPropertyName("title")]
        public string? Title { get; init; }

        [JsonPropertyName("url")]
        public string? Url { get; init; }

        [JsonPropertyName("content")]
        public string? Content { get; init; }
    }
}
