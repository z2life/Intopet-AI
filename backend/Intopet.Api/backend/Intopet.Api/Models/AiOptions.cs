namespace Intopet.Api.Models;

public class AiOptions
{
    public string BaseUrl { get; set; } = "";
    public string ApiKey { get; set; } = "";
    public string Model { get; set; } = "";
    public double Temperature { get; set; } = 0.7;
    public int MaxHistory { get; set; } = 20;
}
