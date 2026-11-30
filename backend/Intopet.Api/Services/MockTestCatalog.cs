using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

public sealed record MockTestQuestion(
    string Id,
    string Category,
    string Difficulty,
    string Prompt,
    IReadOnlyDictionary<string, string> Options,
    string Answer,
    string Explanation);

public static class MockTestCatalog
{
    public const string TestId = "developer-fundamentals";
    public const int DurationSeconds = 600;
    public const int QuestionCount = 10;

    public static readonly IReadOnlyList<MockTestQuestion> Questions =
    [
        new("q1", "Algorithms", "Easy", "What is the time complexity of binary search on a sorted array?",
            Options(("A", "O(1)"), ("B", "O(log n)"), ("C", "O(n)"), ("D", "O(n log n)")),
            "B", "Each step halves the remaining search range, so the number of steps grows logarithmically."),
        new("q2", "Algorithms", "Easy", "Which approach is best for finding a pair with a target sum in a sorted array?",
            Options(("A", "Nested loops"), ("B", "Binary search for every pair"), ("C", "Two pointers from both ends"), ("D", "Depth-first search")),
            "C", "Two pointers can move inward based on the current sum and solve this in linear time."),
        new("q3", "Algorithms", "Intermediate", "What is the worst-case time complexity of merge sort?",
            Options(("A", "O(log n)"), ("B", "O(n)"), ("C", "O(n log n)"), ("D", "O(n^2)")),
            "C", "Merge sort divides the input into logarithmically many levels and processes all n items at each level."),
        new("q4", "Algorithms", "Intermediate", "Which traversal finds the shortest path in an unweighted graph?",
            Options(("A", "Depth-first search"), ("B", "Breadth-first search"), ("C", "In-order traversal"), ("D", "Binary search")),
            "B", "Breadth-first search visits vertices by distance, so the first visit gives the shortest unweighted path."),
        new("q5", "Data Structures", "Easy", "Which data structure follows FIFO order?",
            Options(("A", "Stack"), ("B", "Queue"), ("C", "Tree"), ("D", "Heap")),
            "B", "A queue removes items in the same order they were added: first in, first out."),
        new("q6", "Data Structures", "Easy", "Which data structure is most directly associated with LIFO behavior?",
            Options(("A", "Queue"), ("B", "Stack"), ("C", "Hash table"), ("D", "Graph")),
            "B", "A stack removes the most recently added item first: last in, first out."),
        new("q7", "Data Structures", "Intermediate", "What is the average lookup complexity of a well-distributed hash table?",
            Options(("A", "O(1)"), ("B", "O(log n)"), ("C", "O(n)"), ("D", "O(n log n)")),
            "A", "A well-distributed hash table typically locates an item in constant average time."),
        new("q8", "Data Structures", "Intermediate", "In a binary search tree, which traversal visits keys in sorted order?",
            Options(("A", "Pre-order"), ("B", "Post-order"), ("C", "In-order"), ("D", "Level-order")),
            "C", "In-order traversal visits the left subtree, node, then right subtree, producing sorted keys in a BST."),
        new("q9", "Web & HTTP", "Easy", "Which HTTP status code means a resource was not found?",
            Options(("A", "200"), ("B", "301"), ("C", "404"), ("D", "500")),
            "C", "404 Not Found indicates that the requested resource could not be located."),
        new("q10", "Web & HTTP", "Easy", "Which status code usually indicates that a resource was created successfully?",
            Options(("A", "200"), ("B", "201"), ("C", "204"), ("D", "304")),
            "B", "201 Created is the standard response for a request that creates a resource."),
        new("q11", "Web & HTTP", "Intermediate", "Which HTTP method is defined as idempotent and commonly replaces a resource?",
            Options(("A", "POST"), ("B", "PATCH"), ("C", "PUT"), ("D", "CONNECT")),
            "C", "PUT replaces a resource representation and repeated identical requests have the same intended effect."),
        new("q12", "Web & HTTP", "Intermediate", "What does CORS primarily control in a browser?",
            Options(("A", "Database access"), ("B", "Cross-origin requests"), ("C", "Password hashing"), ("D", "DNS caching")),
            "B", "Cross-Origin Resource Sharing lets a server specify which browser origins may access its resources."),
        new("q13", "Databases", "Easy", "What does a primary key guarantee in a relational database?",
            Options(("A", "Rows are sorted alphabetically"), ("B", "Each row can be uniquely identified"), ("C", "Every column is encrypted"), ("D", "The table has no null values")),
            "B", "A primary key uniquely identifies each row and cannot contain null values."),
        new("q14", "Databases", "Easy", "Which SQL clause filters rows before grouping?",
            Options(("A", "HAVING"), ("B", "ORDER BY"), ("C", "WHERE"), ("D", "LIMIT")),
            "C", "WHERE filters source rows before grouping and aggregate calculations."),
        new("q15", "Databases", "Intermediate", "What is a common trade-off of adding an index to a table?",
            Options(("A", "Reads can be faster, writes need index maintenance"), ("B", "It removes the need for backups"), ("C", "It guarantees sorted query output"), ("D", "It prevents duplicate data in every column")),
            "A", "Indexes can speed up lookups but require storage and extra work on inserts, updates, and deletes."),
        new("q16", "Databases", "Intermediate", "Which ACID property means a transaction either fully succeeds or has no effect?",
            Options(("A", "Consistency"), ("B", "Isolation"), ("C", "Durability"), ("D", "Atomicity")),
            "D", "Atomicity ensures the transaction is applied completely or rolled back completely."),
        new("q17", "Git", "Easy", "Which Git command creates a new branch and switches to it?",
            Options(("A", "git merge feature"), ("B", "git branch -d feature"), ("C", "git switch -c feature"), ("D", "git status feature")),
            "C", "git switch -c creates the branch and checks it out in one command."),
        new("q18", "Git", "Easy", "Which command shows the current working tree and staged changes?",
            Options(("A", "git log"), ("B", "git status"), ("C", "git fetch"), ("D", "git tag")),
            "B", "git status summarizes changed, staged, and untracked files."),
        new("q19", "Git", "Intermediate", "What does git fetch do?",
            Options(("A", "Downloads remote updates without merging them"), ("B", "Deletes a remote branch"), ("C", "Creates a local commit"), ("D", "Rewrites the current branch history")),
            "A", "git fetch updates remote-tracking references without integrating the changes into your current branch."),
        new("q20", "Git", "Intermediate", "What is the main purpose of a pull request?",
            Options(("A", "Request review and propose changes for integration"), ("B", "Rename a local file"), ("C", "Restore a deleted database"), ("D", "Create a password-protected commit")),
            "A", "A pull request provides a place to review, discuss, and integrate proposed changes.")
    ];

    public static MockTestSummaryDto Summary => new(
        TestId,
        "Developer Fundamentals · Adaptive Mix",
        "A fresh selection of questions across algorithms, data structures, web, databases, and Git each time.",
        DurationSeconds,
        QuestionCount);

    public static IReadOnlyList<MockTestQuestion> SelectQuestions()
    {
        var selected = Questions
            .GroupBy(question => question.Category)
            .Select(group => group.ElementAt(Random.Shared.Next(group.Count())))
            .ToList();
        var selectedIds = selected.Select(question => question.Id).ToHashSet(StringComparer.Ordinal);
        selected.AddRange(Questions
            .Where(question => !selectedIds.Contains(question.Id))
            .OrderBy(_ => Random.Shared.Next())
            .Take(QuestionCount - selected.Count));
        return selected.OrderBy(_ => Random.Shared.Next()).ToArray();
    }

    public static IReadOnlyList<MockTestQuestionDto> PublicQuestions(IEnumerable<MockTestQuestion> questions) => questions
        .Select(question => new MockTestQuestionDto(
            question.Id, question.Category, question.Difficulty, question.Prompt, question.Options))
        .ToArray();

    private static IReadOnlyDictionary<string, string> Options(params (string Key, string Value)[] pairs) =>
        pairs.ToDictionary(pair => pair.Key, pair => pair.Value);
}
