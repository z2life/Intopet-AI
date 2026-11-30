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

        var attempt = new MockTestAttempt
        {
            OwnerUserId = ownerUserId,
            TestId = testId,
            StartedAtUtc = DateTime.UtcNow
        };
        _db.MockTestAttempts.Add(attempt);
        await _db.SaveChangesAsync(cancellationToken);

        return new MockTestAttemptDto(
            attempt.Id,
            testId,
            attempt.StartedAtUtc,
            MockTestCatalog.DurationSeconds,
            MockTestCatalog.PublicQuestions);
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

        var answers = request.Answers
            .Where(answer => MockTestCatalog.Questions.Any(question => question.Id == answer.Key))
            .ToDictionary(answer => answer.Key, answer => answer.Value.Trim().ToUpperInvariant());

        var results = MockTestCatalog.Questions
            .Select(question => new MockTestQuestionResultDto(
                question.Id,
                answers.TryGetValue(question.Id, out var answer) &&
                answer.Equals(question.Answer, StringComparison.OrdinalIgnoreCase),
                question.Answer,
                question.Explanation))
            .ToArray();

        attempt.SubmittedAtUtc = DateTime.UtcNow;
        attempt.TimedOut = attempt.SubmittedAtUtc.Value - attempt.StartedAtUtc >
                           TimeSpan.FromSeconds(MockTestCatalog.DurationSeconds);
        attempt.Score = results.Count(result => result.Correct);
        attempt.AnswersJson = JsonSerializer.Serialize(answers);
        await _db.SaveChangesAsync(cancellationToken);

        return new MockTestResultDto(
            attempt.Score.Value,
            results.Length,
            attempt.TimedOut,
            results);
    }
}
