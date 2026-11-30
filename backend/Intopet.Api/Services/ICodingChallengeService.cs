using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

public interface ICodingChallengeService
{
    Task<ChallengeSubmissionDto> SubmitAsync(
        string slug,
        CodeRunRequestDto request,
        CancellationToken cancellationToken);
}
