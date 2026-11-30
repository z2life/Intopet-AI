using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

public interface ICodeRunnerService
{
    Task<CodeRunResponseDto> RunAsync(CodeRunRequestDto request, CancellationToken cancellationToken);
}
