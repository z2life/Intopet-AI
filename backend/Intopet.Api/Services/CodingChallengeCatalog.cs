using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

public sealed record ChallengeTestCase(string Input, string ExpectedOutput);

public sealed record CodingChallengeDefinition(
    string Slug,
    string Title,
    string Difficulty,
    string Description,
    string InputFormat,
    string OutputFormat,
    string[] Topics,
    IReadOnlyDictionary<string, string> StarterCode,
    IReadOnlyList<ChallengeTestCase> TestCases)
{
    public CodingChallengeDto ToDto() => new(
        Slug,
        Title,
        Difficulty,
        Description,
        InputFormat,
        OutputFormat,
        Topics,
        TestCases.Take(1).Select(test => new ChallengeExampleDto(test.Input.TrimEnd(), test.ExpectedOutput)).ToArray(),
        StarterCode,
        TestCases.Count - 1);
}

public static class CodingChallengeCatalog
{
    private static readonly IReadOnlyDictionary<string, string> Templates =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["python"] = """
import sys

def solve():
    data = sys.stdin.read().split()
    # TODO: parse the input and print the required answer

if __name__ == "__main__":
    solve()
""",
            ["javascript"] = """
const fs = require("fs");
const data = fs.readFileSync(0, "utf8").trim().split(/\s+/);
// TODO: parse the input and print the required answer
""",
            ["java"] = """
import java.util.*;

public class Main {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        // TODO: parse the input and print the required answer
    }
}
""",
            ["cpp"] = """
#include <bits/stdc++.h>
using namespace std;

int main() {
    ios::sync_with_stdio(false);
    cin.tie(nullptr);
    // TODO: parse the input and print the required answer
    return 0;
}
"""
        };

    public static readonly IReadOnlyList<CodingChallengeDefinition> All =
    [
        new(
            "two-sum",
            "Two Sum",
            "Easy",
            "Given an integer array and a target, return the indices of two numbers whose sum equals the target. Exactly one answer exists.",
            "The first line contains n. The second line contains n integers. The final line contains the target.",
            "Print the two zero-based indices in ascending order, separated by one space.",
            ["Array", "Hash map"],
            Templates,
            [
                new("4\n2 7 11 15\n9\n", "0 1"),
                new("3\n3 2 4\n6\n", "1 2"),
                new("2\n3 3\n6\n", "0 1")
            ]),
        new(
            "reverse-string",
            "Reverse String",
            "Easy",
            "Read a string and print its characters in reverse order.",
            "The first line contains a non-empty string with no spaces.",
            "Print the reversed string on one line.",
            ["String", "Two pointers"],
            Templates,
            [
                new("hello\n", "olleh"),
                new("coding\n", "gnidoc"),
                new("a\n", "a")
            ]),
        new(
            "fibonacci-number",
            "Fibonacci Number",
            "Easy",
            "Return the n-th Fibonacci number. F(0) = 0, F(1) = 1, and F(n) = F(n-1) + F(n-2).",
            "The input contains one integer n where 0 <= n <= 45.",
            "Print F(n) as an integer.",
            ["Math", "Dynamic programming"],
            Templates,
            [
                new("0\n", "0"),
                new("10\n", "55"),
                new("20\n", "6765")
            ])
    ];

    public static CodingChallengeDefinition? Find(string slug) =>
        All.FirstOrDefault(challenge => challenge.Slug.Equals(slug, StringComparison.Ordinal));
}
