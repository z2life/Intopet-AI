using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Intopet.Api.Models;
using Microsoft.Extensions.Options;

namespace Intopet.Api.Services;

/// <summary>
/// Talks to ANY OpenAI-compatible provider (Groq, Gemini, Ollama, OpenRouter...).
/// Change BaseUrl / ApiKey / Model in appsettings.json to switch provider.
/// </summary>
public class AiService : IAiService
{
    private readonly HttpClient _http;
    private readonly AiOptions _opt;
    private readonly ILogger<AiService> _log;

    public AiService(HttpClient http, IOptions<AiOptions> opt, ILogger<AiService> log)
    {
        _http = http;
        _opt = opt.Value;
        _log = log;
    }

    public async Task<string> GetReplyAsync(string systemPrompt, IReadOnlyList<ChatTurn> history, CancellationToken ct)
    {
        var messages = new List<object> { new { role = "system", content = systemPrompt } };
        messages.AddRange(history.Select(h => (object)new { role = h.Role, content = h.Content }));

        var body = new { model = _opt.Model, messages, temperature = _opt.Temperature };

        using var req = new HttpRequestMessage(HttpMethod.Post, $"{_opt.BaseUrl.TrimEnd('/')}/chat/completions")
        {
            Content = JsonContent.Create(body)
        };
        if (!string.IsNullOrWhiteSpace(_opt.ApiKey))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _opt.ApiKey);

        using var res = await _http.SendAsync(req, ct);
        var json = await res.Content.ReadAsStringAsync(ct);

        if (!res.IsSuccessStatusCode)
        {
            _log.LogError("AI provider returned {Status}: {Body}", (int)res.StatusCode, json);
            throw new InvalidOperationException(
                $"AI provider error ({(int)res.StatusCode}). Check Ai:ApiKey, Ai:Model and Ai:BaseUrl.");
        }

        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("choices")[0]
                  .GetProperty("message").GetProperty("content").GetString() ?? "";
    }
}
