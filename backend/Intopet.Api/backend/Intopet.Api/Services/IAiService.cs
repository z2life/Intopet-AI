namespace Intopet.Api.Services;

public record ChatTurn(string Role, string Content);

public interface IAiService
{
    Task<string> GetReplyAsync(string systemPrompt, IReadOnlyList<ChatTurn> history, CancellationToken ct);
}
