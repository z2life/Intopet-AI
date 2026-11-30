namespace Intopet.Api.Models;

public class MockTestAttempt
{
    public int Id { get; set; }
    public int OwnerUserId { get; set; }
    public string TestId { get; set; } = string.Empty;
    public string QuestionIds { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAtUtc { get; set; }
    public int? Score { get; set; }
    public bool TimedOut { get; set; }
    public string AnswersJson { get; set; } = "{}";
    public AppUser? OwnerUser { get; set; }
}
