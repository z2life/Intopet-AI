using System.ComponentModel.DataAnnotations;

namespace Intopet.Api.DTOs;

public record ChallengeExampleDto(string Input, string Output);

public record CodingChallengeDto(
    string Slug,
    string Title,
    string Difficulty,
    string Description,
    string InputFormat,
    string OutputFormat,
    string[] Topics,
    IReadOnlyList<ChallengeExampleDto> Examples,
    IReadOnlyDictionary<string, string> StarterCode,
    int HiddenTestCount);

public record ChallengeTestResultDto(int CaseNumber, bool Passed, string? Output, string? Error);

public record ChallengeSubmissionDto(
    string Status,
    int Passed,
    int Total,
    int ScorePercent,
    IReadOnlyList<ChallengeTestResultDto> Results);

public record MockTestSummaryDto(string Id, string Title, string Description, int DurationSeconds, int QuestionCount);

public record MockTestQuestionDto(
    string Id,
    string Category,
    string Difficulty,
    string Prompt,
    IReadOnlyDictionary<string, string> Options);

public record MockTestAttemptDto(
    int AttemptId,
    string TestId,
    DateTime StartedAtUtc,
    int DurationSeconds,
    IReadOnlyList<MockTestQuestionDto> Questions);

public record MockTestSubmitRequestDto(
    int AttemptId,
    [property: Required] IReadOnlyDictionary<string, string> Answers);

public record MockTestQuestionResultDto(
    string Id,
    string Category,
    string Difficulty,
    bool Correct,
    string CorrectAnswer,
    string Explanation);

public record MockTestResultDto(
    int Score,
    int Total,
    int ScorePercent,
    int Unanswered,
    bool TimedOut,
    IReadOnlyList<MockTestQuestionResultDto> Questions);

public record MockTestHistoryDto(
    int AttemptId,
    int Score,
    int Total,
    int ScorePercent,
    bool TimedOut,
    DateTime StartedAtUtc,
    DateTime SubmittedAtUtc);
