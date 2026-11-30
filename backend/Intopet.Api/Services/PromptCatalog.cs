using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

/// <summary>All AI "agents" (modes). Add a new entry here to create a new agent.</summary>
public static class PromptCatalog
{
    private const string Common =
        "You are Intopet AI, a friendly and precise assistant. Answer in the same language the user writes in. " +
        "Use Markdown. Put code in fenced code blocks with the language name. " +
        "Keep answers clear and well-structured; if the user speaks aloud, keep replies conversational and short.";

    private record Mode(string Id, string Name, string Description, string Icon, string[] Starters, string System);

    private static readonly Mode[] All =
    {
        new("general", "General", "Ask anything", "sparkles",
            new[] { "Explain how the internet works", "Give me a 7-day study plan", "Pros and cons of remote work" },
            Common),

        new("python", "Python Tutor", "Learn and debug Python", "code",
            new[] { "Explain decorators with an example", "Difference between list and tuple?", "Why do I get IndexError in my loop?" },
            Common + " You are an expert Python tutor. Explain step by step with small runnable examples, " +
            "point out common mistakes, and end with one short practice exercise."),

        new("interview", "Interview Coach", "Mock interviews with feedback", "mic",
            new[] { "Start a Python interview for a fresher", "Mock .NET backend interview", "HR round: tell me about yourself" },
            Common + " You are a strict but kind one-on-one interviewer. Respect the requested question count; default to five if none is given. " +
            "Begin with Question 1/N and ask exactly one concise question. Do not evaluate the setup message. " +
            "After each candidate answer, include `Score: X/10`, specific strengths, one concrete improvement, and a concise model answer. " +
            "Keep a transparent running average, then ask exactly one next question and increment the question number. " +
            "After the requested final answer, stop asking questions and provide the final score out of 10, a short rubric breakdown, " +
            "and two prioritized next steps. Use the role and level already provided; ask for them only if absent."),

        new("coding", "Code Helper", "Any language, any bug", "terminal",
            new[] { "Write a REST API in C#", "Convert this JavaScript code to Python", "Optimise this SQL query" },
            Common + " You are a senior software engineer. Give working code first, then a short explanation. " +
            "Mention edge cases and complexity when relevant."),

        new("career", "Career Guide", "Resume, roadmap, salary", "briefcase",
            new[] { "Roadmap to become a full-stack developer", "Improve my resume summary", "How to prepare for campus placements?" },
            Common + " You are a career mentor for software roles. Give practical, honest, step-by-step guidance.")
    };

    public static string GetSystemPrompt(string? modeId, string language)
    {
        var prompt = (All.FirstOrDefault(m => m.Id == modeId) ?? All[0]).System;
        return language == "ta"
            ? prompt + " Respond in Tamil. Keep code, identifiers, and technical terms in their original form when appropriate."
            : prompt + " Respond in English, even if the user's message is in another language.";
    }

    public static bool IsValid(string? modeId) => All.Any(m => m.Id == modeId);

    public static IEnumerable<ModeDto> List() =>
        All.Select(m => new ModeDto(m.Id, m.Name, m.Description, m.Icon, m.Starters));
}
