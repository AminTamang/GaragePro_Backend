using System.Net;
using System.Net.Mail;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace GaragePro.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> emailOptions, ILogger<EmailService> logger)
    {
        _emailSettings = emailOptions.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        ValidateSettings();

        var smtpUsername = _emailSettings.SmtpUsername!.Trim();
        var smtpPassword = NormalizePassword(_emailSettings.SmtpPassword!);
        var fromEmail = _emailSettings.FromEmail!.Trim();
        var smtpHost = _emailSettings.SmtpHost!.Trim();
        var recipientEmail = toEmail.Trim();

        using var mailMessage = new MailMessage
        {
            From = new MailAddress(fromEmail, _emailSettings.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };

        mailMessage.To.Add(recipientEmail);

        using var smtpClient = new SmtpClient(smtpHost, _emailSettings.SmtpPort)
        {
            EnableSsl = _emailSettings.EnableSsl,
            UseDefaultCredentials = false,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Credentials = new NetworkCredential(smtpUsername, smtpPassword)
        };

        await smtpClient.SendMailAsync(mailMessage);
        _logger.LogInformation("SMTP email sent successfully to {Email}. Subject: {Subject}", recipientEmail, subject);
    }

    private void ValidateSettings()
    {
        if (string.IsNullOrWhiteSpace(_emailSettings.SmtpHost) ||
            string.IsNullOrWhiteSpace(_emailSettings.SmtpUsername) ||
            string.IsNullOrWhiteSpace(_emailSettings.SmtpPassword) ||
            string.IsNullOrWhiteSpace(_emailSettings.FromEmail) ||
            string.IsNullOrWhiteSpace(_emailSettings.FromName))
        {
            throw new InvalidOperationException(
                "Email settings are incomplete. Configure SmtpHost, SmtpUsername, SmtpPassword, FromEmail, and FromName in appsettings.json.");
        }
    }

    private static string NormalizePassword(string password)
    {
        return password.Replace(" ", string.Empty).Trim();
    }
}
