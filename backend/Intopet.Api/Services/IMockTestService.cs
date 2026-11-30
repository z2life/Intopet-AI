using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

public interface IMockTestService
{
    Task<MockTestAttemptDto> StartAsync(string testId, int ownerUserId, CancellationToken cancellationToken);
    Task<MockTestResultDto> SubmitAsync(MockTestSubmitRequestDto request, int ownerUserId, CancellationToken cancellationToken);
    Task<IReadOnlyList<MockTestHistoryDto>> GetHistoryAsync(int ownerUserId, CancellationToken cancellationToken);
}
