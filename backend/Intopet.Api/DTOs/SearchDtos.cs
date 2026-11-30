using System.ComponentModel.DataAnnotations;

namespace Intopet.Api.DTOs;

public record SearchRequestDto(
    [property: Required, StringLength(200, MinimumLength = 2)] string Query,
    bool IncludeWeb);

public record WebSourceDto(string Title, string Url, string Snippet);

public record AppSearchResultDto(
    string Type,
    string Title,
    string Snippet,
    int? SessionId,
    string? ChallengeSlug,
    string? Url);

public record SearchResponseDto(
    IReadOnlyList<AppSearchResultDto> AppResults,
    IReadOnlyList<WebSourceDto> WebResults);
