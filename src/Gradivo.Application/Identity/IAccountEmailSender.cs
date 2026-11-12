namespace Gradivo.Application.Identity;

public interface IAccountEmailSender
{
    Task SendAsync(AccountEmailMessage message, CancellationToken cancellationToken = default);
}

public sealed record AccountEmailMessage(string RecipientEmail, string Subject, string HtmlBody, string TextBody);
