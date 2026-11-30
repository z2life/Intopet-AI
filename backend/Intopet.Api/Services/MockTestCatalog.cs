using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

public sealed record MockTestQuestion(
    string Id,
    string Prompt,
    IReadOnlyDictionary<string, string> Options,
    string Answer,
    string Explanation);

public static class MockTestCatalog
{
    public const string TestId = "developer-fundamentals";
    public const int DurationSeconds = 300;

    public static readonly IReadOnlyList<MockTestQuestion> Questions =
    [
        new("q1", "What is the time complexity of binary search on a sorted array?",
            Options(("A", "O(1)"), ("B", "O(log n)"), ("C", "O(n)"), ("D", "O(n log n)")),
            "B", "Each step halves the remaining search range, so the number of steps grows logarithmically."),
        new("q2", "Which data structure follows FIFO order?",
            Options(("A", "Stack"), ("B", "Queue"), ("C", "Tree"), ("D", "Heap")),
            "B", "A queue removes items in the same order they were added: first in, first out."),
        new("q3", "Which HTTP status code means a resource was not found?",
            Options(("A", "200"), ("B", "301"), ("C", "404"), ("D", "500")),
            "C", "404 Not Found indicates that the requested resource could not be located."),
        new("q4", "What does a primary key guarantee in a relational database?",
            Options(("A", "Rows are sorted alphabetically"), ("B", "Each row can be uniquely identified"), ("C", "Every column is encrypted"), ("D", "The table has no null values")),
            "B", "A primary key uniquely identifies each row and cannot contain null values."),
        new("q5", "Which Git command creates a new branch and switches to it?",
            Options(("A", "git merge feature"), ("B", "git branch -d feature"), ("C", "git switch -c feature"), ("D", "git status feature")),
            "C", "git switch -c creates the branch and checks it out in one command.")
    ];

    public static MockTestSummaryDto Summary => new(
        TestId,
        "Developer Fundamentals",
        "A short timed assessment covering algorithms, data structures, HTTP, databases, and Git.",
        DurationSeconds,
        Questions.Count);

    public static IReadOnlyList<MockTestQuestionDto> PublicQuestions => Questions
        .Select(question => new MockTestQuestionDto(question.Id, question.Prompt, question.Options))
        .ToArray();

    private static IReadOnlyDictionary<string, string> Options(params (string Key, string Value)[] pairs) =>
        pairs.ToDictionary(pair => pair.Key, pair => pair.Value);
}
