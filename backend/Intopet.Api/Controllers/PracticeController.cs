using System.Security.Claims;
using Intopet.Api.DTOs;
using Intopet.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Intopet.Api.Controllers;

[ApiController]
[Authorize]
[AutoValidateAntiforgeryToken]
[Route("api/practice")]
public sealed class PracticeController : ControllerBase
{
    private readonly ICodingChallengeService _challenges;
    private readonly IMockTestService _tests;

    public PracticeController(ICodingChallengeService challenges, IMockTestService tests)
    {
        _challenges = challenges;
        _tests = tests;
    }

    [HttpGet("challenges")]
    public ActionResult<IReadOnlyList<CodingChallengeDto>> GetChallenges() =>
        Ok(CodingChallengeCatalog.All.Select(challenge => challenge.ToDto()).ToArray());

    [HttpPost("challenges/{slug}/submit")]
    [EnableRateLimiting("challenge")]
    public async Task<ActionResult<ChallengeSubmissionDto>> SubmitChallenge(
        string slug,
        [FromBody] CodeRunRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _challenges.SubmitAsync(slug, request, cancellationToken));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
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

    [HttpGet("tests")]
    public ActionResult<IReadOnlyList<MockTestSummaryDto>> GetTests() =>
        Ok(new[] { MockTestCatalog.Summary });

    [HttpGet("tests/history")]
    public async Task<ActionResult<IReadOnlyList<MockTestHistoryDto>>> GetTestHistory(
        CancellationToken cancellationToken)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await _tests.GetHistoryAsync(userId, cancellationToken));
    }

    [HttpPost("tests/{testId}/start")]
    [EnableRateLimiting("mock-test")]
    public async Task<ActionResult<MockTestAttemptDto>> StartTest(
        string testId,
        CancellationToken cancellationToken)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _tests.StartAsync(testId, userId, cancellationToken));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpPost("tests/submit")]
    [EnableRateLimiting("mock-test")]
    public async Task<ActionResult<MockTestResultDto>> SubmitTest(
        [FromBody] MockTestSubmitRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _tests.SubmitAsync(request, userId, cancellationToken));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
}
