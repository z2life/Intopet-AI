using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

public interface IChatService
{
    Task<ChatResponseDto> SendAsync(ChatRequestDto request, int ownerUserId, CancellationToken ct);
    Task<IReadOnlyList<SessionDto>> GetSessionsAsync(int ownerUserId, CancellationToken ct);
    Task<IReadOnlyList<MessageDto>> GetMessagesAsync(int sessionId, int ownerUserId, CancellationToken ct);
    Task<bool> DeleteSessionAsync(int sessionId, int ownerUserId, CancellationToken ct);
}
