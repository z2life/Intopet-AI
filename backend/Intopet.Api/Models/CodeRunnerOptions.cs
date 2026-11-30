namespace Intopet.Api.Models;

public class CodeRunnerOptions
{
    public string BaseUrl { get; set; } = "https://ce.judge0.com";
    public string ApiKey { get; set; } = string.Empty;
    public int PollAttempts { get; set; } = 18;
    public int PollIntervalMilliseconds { get; set; } = 750;
}
