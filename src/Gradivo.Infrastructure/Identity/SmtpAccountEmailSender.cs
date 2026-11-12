using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using Gradivo.Application.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gradivo.Infrastructure.Identity;

public sealed class SmtpAccountEmailSender(
    IOptions<EmailDeliveryOptions> options,
    ILogger<SmtpAccountEmailSender> logger) : IAccountEmailSender
{
    public async Task SendAsync(AccountEmailMessage message, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.Host) || string.IsNullOrWhiteSpace(settings.FromAddress))
        {
            throw new InvalidOperationException(
                "Email delivery is not configured. Set Email:Host and Email:FromAddress before enabling account email flows.");
        }

        using var client = new SmtpClient(settings.Host, settings.Port)
        {
            EnableSsl = settings.UseSsl
        };

        if (!string.IsNullOrWhiteSpace(settings.UserName))
        {
            client.Credentials = new NetworkCredential(settings.UserName, settings.Password);
        }

        using var mail = new MailMessage
        {
            From = new MailAddress(settings.FromAddress, settings.FromName),
            Subject = message.Subject,
            SubjectEncoding = Encoding.UTF8
        };
        mail.To.Add(message.RecipientEmail);
        mail.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(
            message.TextBody,
            Encoding.UTF8,
            MediaTypeNames.Text.Plain));
        mail.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(
            message.HtmlBody,
            Encoding.UTF8,
            MediaTypeNames.Text.Html));

        logger.LogInformation("Submitting an account email to the configured SMTP server.");
        await client.SendMailAsync(mail, cancellationToken);
        logger.LogInformation("The configured SMTP server accepted an account email.");
    }
}
