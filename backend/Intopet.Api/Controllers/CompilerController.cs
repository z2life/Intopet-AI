using Intopet.Api.DTOs;
using Intopet.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Intopet.Api.Controllers;

[ApiController]
[Authorize]
[AutoValidateAntiforgeryToken]
[Route("api/compiler")]
public class CompilerController : ControllerBase
{
    private readonly ICodeRunnerService _codeRunner;

    public CompilerController(ICodeRunnerService codeRunner) => _codeRunner = codeRunner;

    [HttpPost("run")]
    [EnableRateLimiting("compiler")]
    public async Task<ActionResult<CodeRunResponseDto>> Run(
        CodeRunRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _codeRunner.RunAsync(request, cancellationToken));
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "The external code runner is unavailable. Please try again later." });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "The external code runner returned an invalid response." });
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode(StatusCodes.Status504GatewayTimeout,
                new { error = "Code execution timed out. Please try again." });
        }
    }
}
