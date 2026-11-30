using System.Security.Claims;
using Intopet.Api.Data;
using Intopet.Api.DTOs;
using Intopet.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Intopet.Api.Controllers;

[ApiController]
[Authorize]
[AutoValidateAntiforgeryToken]
[Route("api/search")]
public sealed class SearchController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebSearchService _webSearch;

    public SearchController(AppDbContext db, IWebSearchService webSearch)
    {
        _db = db;
        _webSearch = webSearch;
    }

    [HttpPost]
    [EnableRateLimiting("search")]
    public async Task<ActionResult<SearchResponseDto>> Search(
        [FromBody] SearchRequestDto request,
        CancellationToken cancellationToken)
    {
        var query = request.Query.Trim();
        if (query.Length < 2 || query.Length > 200)
            return BadRequest(new { error = "Search must be between 2 and 200 characters." });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var appResults = await _db.Sessions
            .Where(session => session.OwnerUserId == userId &&
                             (session.Title.Contains(query) ||
                              session.Messages.Any(message => message.Content.Contains(query))))
            .OrderByDescending(session => session.UpdatedAt)
            .Take(10)
            .Select(session => new AppSearchResultDto(
                "chat",
                session.Title,
                session.Messages
                    .Where(message => message.Content.Contains(query))
                    .OrderByDescending(message => message.Id)
                    .Select(message => message.Content)
                    .FirstOrDefault() ?? session.Title,
                session.Id,
                null,
                null))
            .ToListAsync(cancellationToken);
        appResults = appResults
            .Select(result => result with
            {
                Snippet = result.Snippet.Length > 500 ? result.Snippet[..500] : result.Snippet
            })
            .ToList();

        var matchingChallenges = CodingChallengeCatalog.All
            .Where(challenge => challenge.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                challenge.Description.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                challenge.Topics.Any(topic => topic.Contains(query, StringComparison.OrdinalIgnoreCase)))
            .Take(10)
            .Select(challenge => new AppSearchResultDto(
                "challenge",
                challenge.Title,
                challenge.Description,
                null,
                challenge.Slug,
                null));

        appResults.AddRange(matchingChallenges);

        IReadOnlyList<WebSourceDto> webResults;
        try
        {
            webResults = request.IncludeWeb
                ? await _webSearch.SearchAsync(query, cancellationToken)
                : Array.Empty<WebSourceDto>();
        }
        catch (SearchNotConfiguredException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = ex.Message });
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "The web search provider is unavailable. Please try again later." });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "The web search provider returned an invalid response." });
        }

        return Ok(new SearchResponseDto(appResults, webResults));
    }
}
