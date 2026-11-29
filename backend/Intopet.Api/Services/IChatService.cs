using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

public interface IChatService
{
    Task<ChatResponseDto> SendAsync(ChatRequestDto request, CancellationToken ct);
    Task<IReadOnlyList<SessionDto>> GetSessionsAsync(CancellationToken ct);
    Task<IReadOnlyList<MessageDto>> GetMessagesAsync(int sessionId, CancellationToken ct);
    Task<bool> DeleteSessionAsync(int sessionId, CancellationToken ct);
}
