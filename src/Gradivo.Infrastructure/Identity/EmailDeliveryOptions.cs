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
