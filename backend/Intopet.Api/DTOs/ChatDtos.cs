using System.ComponentModel.DataAnnotations;

namespace Intopet.Api.DTOs;

public record ChatRequestDto
{
    public int? SessionId { get; init; }

    [Required, StringLength(8000, MinimumLength = 1)]
    public string Message { get; init; } = "";

    public string? Mode { get; init; }
    public string Language { get; init; } = "en";
    public bool SearchWeb { get; init; }
}

public record ChatResponseDto(int SessionId, string Title, MessageDto Reply);

public record MessageDto(int Id, string Role, string Content, DateTime CreatedAt);

public record SessionDto(int Id, string Title, string Mode, DateTime UpdatedAt);

public record ModeDto(string Id, string Name, string Description, string Icon, string[] Starters);
