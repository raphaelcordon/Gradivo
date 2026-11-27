namespace Gradivo.Application.Identity;

public interface IAccountEmailSender
{
    Task SendAsync(AccountEmailMessage message, CancellationToken cancellationToken = default);
}

public static class AccountEmailTemplateKeys
{
    public const string IdentityEmailVerifyEn = "identity.email.verify.en";
    public const string IdentityPasswordResetEn = "identity.password.reset.en";
    public const string IdentityEmailChangeConfirmEn = "identity.email.change.confirm.en";
}

public sealed record AccountEmailMessage(
    string RecipientEmail,
    string Subject,
    string HtmlBody,
    string TextBody,
    string? TemplateKey = null,
    IReadOnlyDictionary<string, object?>? TemplateModel = null);