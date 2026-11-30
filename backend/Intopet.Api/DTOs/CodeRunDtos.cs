using System.ComponentModel.DataAnnotations;

namespace Intopet.Api.DTOs;

public class CodeRunRequestDto
{
    [Required, StringLength(12000, MinimumLength = 1)]
    public string SourceCode { get; set; } = string.Empty;

    [Required, RegularExpression("^(python|javascript|java|cpp)$")]
    public string Language { get; set; } = "python";

    [StringLength(4000)]
    public string Stdin { get; set; } = string.Empty;
}

public record CodeRunResponseDto(
    string Status,
    string? Output,
    string? Error,
    string? CompileOutput,
    string? Message,
    double? TimeSeconds,
    int? MemoryKb);
