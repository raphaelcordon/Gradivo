namespace Gradivo.Infrastructure.Identity;

public sealed class EmailDeliveryOptions
{
    public const string SectionName = "Email";

    public string? Host { get; init; }
    public int Port { get; init; } = 587;
    public bool UseSsl { get; init; } = true;
    public string? UserName { get; init; }
    public string? Password { get; init; }
    public string? FromAddress { get; init; }
    public string? FromName { get; init; } = "Gradivo";
    public string? PublicBaseUrl { get; init; }
}

public sealed class PostmarkSettings
{
    public const string SectionName = "PostmarkSettings";

    public string? ApiToken { get; init; }
    public string? SenderEmail { get; init; }
    public string? SenderName { get; init; }
    public string MessageStream { get; init; } = "outbound";
}

public sealed class PostmarkTemplateOptions
{
    public const string SectionName = "Postmark";

    public Dictionary<string, string> Templates { get; init; } = new();

    public string Resolve(string templateKey)
    {
        if (!Templates.TryGetValue(templateKey, out var templateAlias) || string.IsNullOrWhiteSpace(templateAlias))
        {
            throw new InvalidOperationException(
                $"The Postmark template '{templateKey}' is missing from Postmark:Templates.");
        }

        return templateAlias;
    }
}