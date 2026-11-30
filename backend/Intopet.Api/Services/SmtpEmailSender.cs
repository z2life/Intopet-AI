using System.Net;
using System.Net.Mail;
using Intopet.Api.Models;
using Microsoft.Extensions.Options;

namespace Intopet.Api.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly EmailOptions _options;

    public SmtpEmailSender(IOptions<EmailOptions> options) => _options = options.Value;

    public bool IsConfigured => _options.IsConfigured;

    public async Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken)
    {
        if (!IsConfigured)
            throw new InvalidOperationException("Password reset email is not configured on the server.");

        using var message = new MailMessage(
            new MailAddress(_options.FromAddress, "Intopet AI"),
            new MailAddress(email))
        {
            Subject = "Reset your Intopet AI password",
            Body = $"Use this link within 30 minutes to reset your password:\r\n\r\n{resetUrl}\r\n\r\nIf you did not request this, you can ignore this email.",
            IsBodyHtml = false
        };
        using var client = new SmtpClient(_options.SmtpHost, _options.SmtpPort)
        {
            EnableSsl = _options.UseSsl,
            UseDefaultCredentials = string.IsNullOrWhiteSpace(_options.Username),
            Credentials = string.IsNullOrWhiteSpace(_options.Username)
                ? CredentialCache.DefaultNetworkCredentials
                : new NetworkCredential(_options.Username, _options.Password)
        };

        await client.SendMailAsync(message, cancellationToken);
    }
}
