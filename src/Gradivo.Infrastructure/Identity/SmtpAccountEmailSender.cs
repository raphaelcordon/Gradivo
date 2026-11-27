using System.Net.Http.Json;
using System.Text.Json;
using Gradivo.Application.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gradivo.Infrastructure.Identity;

public sealed class PostmarkAccountEmailSender(
    HttpClient httpClient,
    IOptions<PostmarkSettings> settingsOptions,
    IOptions<PostmarkTemplateOptions> templateOptions,
    ILogger<PostmarkAccountEmailSender> logger) : IAccountEmailSender
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task SendAsync(AccountEmailMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        var settings = settingsOptions.Value;
        if (string.IsNullOrWhiteSpace(settings.ApiToken) ||
            string.IsNullOrWhiteSpace(settings.SenderEmail) ||
            string.IsNullOrWhiteSpace(settings.SenderName))
        {
            throw new InvalidOperationException(
                "PostmarkSettings requires ApiToken, SenderEmail and SenderName.");
        }

        if (string.IsNullOrWhiteSpace(message.TemplateKey) || message.TemplateModel is null)
        {
            throw new InvalidOperationException(
                "Account emails must specify a Postmark template key and template model.");
        }

        var templateAlias = templateOptions.Value.Resolve(message.TemplateKey);
        var payload = new
        {
            From = $"{settings.SenderName} <{settings.SenderEmail}>",
            To = message.RecipientEmail,
            TemplateAlias = templateAlias,
            TemplateModel = message.TemplateModel,
            MessageStream = settings.MessageStream
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "email/withTemplate")
        {
            Content = JsonContent.Create(payload, options: JsonOptions)
        };
        request.Headers.Add("X-Postmark-Server-Token", settings.ApiToken);

        logger.LogInformation(
            "Submitting an account email through Postmark using template {TemplateKey}.",
            message.TemplateKey);

        using var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError(
                "Postmark rejected an account email using template {TemplateKey} with HTTP status {StatusCode}.",
                message.TemplateKey,
                (int)response.StatusCode);
            throw new InvalidOperationException(
                $"Postmark rejected the account email with HTTP status {(int)response.StatusCode}.");
        }

        logger.LogInformation(
            "Postmark accepted an account email using template {TemplateKey}.",
            message.TemplateKey);
    }
}
