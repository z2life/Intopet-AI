using System.Text.Json;
using Intopet.Api.Data;
using Intopet.Api.DTOs;
using Intopet.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Intopet.Api.Services;

public sealed class MockTestService : IMockTestService
{
    private readonly AppDbContext _db;

    public MockTestService(AppDbContext db) => _db = db;

    public async Task<MockTestAttemptDto> StartAsync(
        string testId,
        int ownerUserId,
        CancellationToken cancellationToken)
    {
        if (testId != MockTestCatalog.TestId)
            throw new KeyNotFoundException("Mock test not found.");

        var questions = MockTestCatalog.SelectQuestions();
        var attempt = new MockTestAttempt
        {
            OwnerUserId = ownerUserId,
            TestId = testId,
            QuestionIds = string.Join(",", questions.Select(question => question.Id)),
            StartedAtUtc = DateTime.UtcNow
        };
        _db.MockTestAttempts.Add(attempt);
        await _db.SaveChangesAsync(cancellationToken);

        return new MockTestAttemptDto(
            attempt.Id,
            testId,
            attempt.StartedAtUtc,
            MockTestCatalog.DurationSeconds,
            MockTestCatalog.PublicQuestions(questions));
    }

    public async Task<MockTestResultDto> SubmitAsync(
        MockTestSubmitRequestDto request,
        int ownerUserId,
        CancellationToken cancellationToken)
    {
        var attempt = await _db.MockTestAttempts.SingleOrDefaultAsync(
            item => item.Id == request.AttemptId && item.OwnerUserId == ownerUserId,
            cancellationToken) ?? throw new KeyNotFoundException("Mock test attempt not found.");

        if (attempt.SubmittedAtUtc is not null)
            throw new InvalidOperationException("This mock test has already been submitted.");

        var selectedIds = attempt.QuestionIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .ToHashSet(StringComparer.Ordinal);
        var questions = MockTestCatalog.Questions
            .Where(question => selectedIds.Contains(question.Id))
            .ToArray();
        if (questions.Length == 0)
            throw new InvalidOperationException("The selected questions for this attempt are unavailable.");

        var answers = request.Answers
            .Where(answer => selectedIds.Contains(answer.Key))
            .ToDictionary(answer => answer.Key, answer => answer.Value.Trim().ToUpperInvariant());

        var results = questions
            .Select(question => new MockTestQuestionResultDto(
                question.Id,
                question.Category,
                question.Difficulty,
                answers.TryGetValue(question.Id, out var answer) &&
                answer.Equals(question.Answer, StringComparison.OrdinalIgnoreCase),
                question.Answer,
                question.Explanation))
            .ToArray();

        var submittedAt = DateTime.UtcNow;
        attempt.SubmittedAtUtc = submittedAt;
        attempt.TimedOut = submittedAt - attempt.StartedAtUtc >
                           TimeSpan.FromSeconds(MockTestCatalog.DurationSeconds);
        attempt.Score = results.Count(result => result.Correct);
        attempt.AnswersJson = JsonSerializer.Serialize(answers);
        await _db.SaveChangesAsync(cancellationToken);

        var unanswered = results.Count(result => !answers.ContainsKey(result.Id));
        return new MockTestResultDto(
            attempt.Score.Value,
            results.Length,
            (int)Math.Round(attempt.Score.Value * 100d / results.Length),
            unanswered,
            attempt.TimedOut,
            results);
    }

    public async Task<IReadOnlyList<MockTestHistoryDto>> GetHistoryAsync(
        int ownerUserId,
        CancellationToken cancellationToken)
    {
        var attempts = await _db.MockTestAttempts
            .Where(item => item.OwnerUserId == ownerUserId && item.SubmittedAtUtc != null && item.Score != null)
            .OrderByDescending(item => item.SubmittedAtUtc)
            .Take(10)
            .ToListAsync(cancellationToken);

        return attempts.Select(attempt =>
        {
            var total = attempt.QuestionIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Length;
            if (total == 0)
                total = 5;
            var score = attempt.Score!.Value;
            return new MockTestHistoryDto(
                attempt.Id,
                score,
                total,
                (int)Math.Round(score * 100d / total),
                attempt.TimedOut,
                attempt.StartedAtUtc,
                attempt.SubmittedAtUtc!.Value);
        }).ToArray();
    }
}
