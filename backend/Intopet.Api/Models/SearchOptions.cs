namespace Intopet.Api.Models;

public class SearchOptions
{
    public string Endpoint { get; set; } = "https://api.tavily.com/search";
    public string ApiKey { get; set; } = "";
    public int MaxResults { get; set; } = 5;
}
