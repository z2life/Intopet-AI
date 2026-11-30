using Intopet.Api.DTOs;

namespace Intopet.Api.Services;

public sealed class CodingChallengeService : ICodingChallengeService
{
    private readonly ICodeRunnerService _codeRunner;

    public CodingChallengeService(ICodeRunnerService codeRunner) => _codeRunner = codeRunner;

    public async Task<ChallengeSubmissionDto> SubmitAsync(
        string slug,
        CodeRunRequestDto request,
        CancellationToken cancellationToken)
    {
        var challenge = CodingChallengeCatalog.Find(slug)
                        ?? throw new KeyNotFoundException("Coding challenge not found.");
        var results = new List<ChallengeTestResultDto>();
        string? failureStatus = null;

        for (var index = 0; index < challenge.TestCases.Count; index++)
        {
            var test = challenge.TestCases[index];
            var run = await _codeRunner.RunAsync(new CodeRunRequestDto
            {
                SourceCode = request.SourceCode,
                Language = request.Language,
                Stdin = test.Input
            }, cancellationToken);

            var output = run.Output?.Trim() ?? string.Empty;
            var passed = run.Status == "Accepted" &&
                         NormalizeOutput(output) == NormalizeOutput(test.ExpectedOutput);
            var error = run.Error ?? run.CompileOutput ?? run.Message;
            results.Add(new ChallengeTestResultDto(index + 1, passed, output, error));
            if (!passed && run.Status != "Accepted")
                failureStatus ??= run.Status;
        }

        var passedCount = results.Count(result => result.Passed);
        var scorePercent = (int)Math.Round(passedCount * 100d / challenge.TestCases.Count);
        var status = passedCount == challenge.TestCases.Count
            ? "Accepted"
            : failureStatus ?? "Wrong Answer";
        return new ChallengeSubmissionDto(status, passedCount, challenge.TestCases.Count, scorePercent, results);
    }

    private static string NormalizeOutput(string value) =>
        string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
