namespace Intopet.Api.Models;

public class EmailOptions
{
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public bool UseSsl { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromAddress { get; set; } = string.Empty;
    public string FrontendUrl { get; set; } = string.Empty;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(SmtpHost) &&
        SmtpPort is > 0 and <= 65535 &&
        !string.IsNullOrWhiteSpace(FromAddress) &&
        (string.IsNullOrWhiteSpace(Username) == string.IsNullOrWhiteSpace(Password)) &&
        Uri.TryCreate(FrontendUrl, UriKind.Absolute, out var frontendUri) &&
        (frontendUri.Scheme == Uri.UriSchemeHttps || frontendUri.IsLoopback && frontendUri.Scheme == Uri.UriSchemeHttp);
}
