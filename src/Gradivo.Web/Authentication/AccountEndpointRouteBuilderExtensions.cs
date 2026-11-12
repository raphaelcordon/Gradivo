using System.Text;
using System.Text.Encodings.Web;
using Gradivo.Application.Identity;
using Gradivo.Infrastructure.Identity;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Gradivo.Web.Authentication;

public static class AccountEndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapGradivoAccountEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/account/actions/register", RegisterAsync).WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoints.MapPost("/account/actions/sign-in", SignInAsync).WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoints.MapPost("/account/actions/sign-out", SignOutAsync).WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoints.MapPost("/account/actions/resend-confirmation", ResendConfirmationAsync).WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoints.MapPost("/account/actions/confirm-email", ConfirmEmailAsync).WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoints.MapPost("/account/actions/forgot-password", ForgotPasswordAsync).WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoints.MapPost("/account/actions/reset-password", ResetPasswordAsync).WithMetadata(new RequireAntiforgeryTokenAttribute());

        return endpoints;
    }

    private static async Task<IResult> RegisterAsync(
        HttpContext context,
        UserManager<ApplicationUser> userManager,
        IAccountEmailSender emailSender,
        IOptions<EmailDeliveryOptions> emailOptions,
        IHostEnvironment environment,
        ILogger<AccountEndpointLogCategory> logger)
    {
        var form = await context.Request.ReadFormAsync(context.RequestAborted);
        var email = form["email"].ToString().Trim();
        var password = form["password"].ToString();
        var confirmPassword = form["confirmPassword"].ToString();

        if (!IsValidEmail(email) || string.IsNullOrWhiteSpace(password) || password != confirmPassword)
        {
            return AccountRedirect("/account/register", "invalid-input");
        }

        var user = new ApplicationUser { UserName = email, Email = email };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return AccountRedirect("/account/register", result.Errors.Any(error => error.Code.Contains("Duplicate", StringComparison.OrdinalIgnoreCase))
                ? "duplicate-email"
                : "password-rejected");
        }

        try
        {
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = CreateActionLink(emailOptions.Value, environment, "/account/confirm-email", user.Id, token);
            await emailSender.SendAsync(new AccountEmailMessage(
                user.Email!,
                "Confirm your Gradivo account",
                $"<p>Confirm your Gradivo account by selecting <a href=\"{HtmlEncoder.Default.Encode(link)}\">Confirm email</a>.</p>",
                $"Confirm your Gradivo account: {link}"), CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Account confirmation email delivery failed");
            return AccountRedirect("/account/resend-confirmation", "delivery-unavailable");
        }

        return AccountRedirect("/account/sign-in", "registration-complete");
    }

    private static async Task<IResult> SignInAsync(
        HttpContext context,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        var form = await context.Request.ReadFormAsync(context.RequestAborted);
        var email = form["email"].ToString().Trim();
        var password = form["password"].ToString();
        var returnUrl = GetSafeReturnUrl(form["returnUrl"].ToString());

        var user = IsValidEmail(email) ? await userManager.FindByEmailAsync(email) : null;
        if (user is null)
        {
            return AccountRedirect("/account/sign-in", "sign-in-failed", returnUrl);
        }

        var result = await signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            return Results.LocalRedirect(returnUrl ?? "/");
        }

        return AccountRedirect("/account/sign-in", result.IsLockedOut ? "locked-out" : "sign-in-failed", returnUrl);
    }

    private static async Task<IResult> SignOutAsync(HttpContext context, SignInManager<ApplicationUser> signInManager)
    {
        await signInManager.SignOutAsync();
        return AccountRedirect("/account/sign-in", "signed-out");
    }

    private static async Task<IResult> ResendConfirmationAsync(
        HttpContext context,
        UserManager<ApplicationUser> userManager,
        IAccountEmailSender emailSender,
        IOptions<EmailDeliveryOptions> emailOptions,
        IHostEnvironment environment,
        ILogger<AccountEndpointLogCategory> logger)
    {
        var form = await context.Request.ReadFormAsync(context.RequestAborted);
        var email = form["email"].ToString().Trim();
        var user = IsValidEmail(email) ? await userManager.FindByEmailAsync(email) : null;

        if (user is { EmailConfirmed: false } && !string.IsNullOrWhiteSpace(user.Email))
        {
            try
            {
                var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                var link = CreateActionLink(emailOptions.Value, environment, "/account/confirm-email", user.Id, token);
                await emailSender.SendAsync(new AccountEmailMessage(
                    user.Email,
                    "Confirm your Gradivo account",
                    $"<p>Confirm your Gradivo account by selecting <a href=\"{HtmlEncoder.Default.Encode(link)}\">Confirm email</a>.</p>",
                    $"Confirm your Gradivo account: {link}"), CancellationToken.None);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Account confirmation email delivery failed");
                return AccountRedirect("/account/resend-confirmation", "delivery-unavailable");
            }
        }

        return AccountRedirect("/account/resend-confirmation", "request-received");
    }

    private static async Task<IResult> ConfirmEmailAsync(
        HttpContext context,
        UserManager<ApplicationUser> userManager,
        ILogger<AccountEndpointLogCategory> logger)
    {
        var form = await context.Request.ReadFormAsync(context.RequestAborted);
        if (!TryReadActionParameters(form["user"].ToString(), form["token"].ToString(), out var userId, out var token))
        {
            logger.LogWarning("Email confirmation received missing or malformed action parameters.");
            return AccountRedirect("/account/confirm-email", "invalid-link");
        }

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            logger.LogWarning("Email confirmation referenced an Identity user that no longer exists.");
            return AccountRedirect("/account/confirm-email", "invalid-link");
        }

        var result = await userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded)
        {
            logger.LogWarning(
                "Identity rejected an email-confirmation token. Error codes: {ErrorCodes}",
                string.Join(", ", result.Errors.Select(error => error.Code)));
        }

        return AccountRedirect("/account/confirm-email", result.Succeeded ? "confirmed" : "invalid-link");
    }

    private static async Task<IResult> ForgotPasswordAsync(
        HttpContext context,
        UserManager<ApplicationUser> userManager,
        IAccountEmailSender emailSender,
        IOptions<EmailDeliveryOptions> emailOptions,
        IHostEnvironment environment,
        ILogger<AccountEndpointLogCategory> logger)
    {
        var form = await context.Request.ReadFormAsync(context.RequestAborted);
        var email = form["email"].ToString().Trim();
        var user = IsValidEmail(email) ? await userManager.FindByEmailAsync(email) : null;

        if (user is { EmailConfirmed: true } && !string.IsNullOrWhiteSpace(user.Email))
        {
            try
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user);
                var link = CreateActionLink(emailOptions.Value, environment, "/account/reset-password", user.Id, token);
                await emailSender.SendAsync(new AccountEmailMessage(
                    user.Email,
                    "Reset your Gradivo password",
                    $"<p>Reset your Gradivo password by selecting <a href=\"{HtmlEncoder.Default.Encode(link)}\">Reset password</a>.</p>",
                    $"Reset your Gradivo password: {link}"), CancellationToken.None);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Password-reset email delivery failed");
                return AccountRedirect("/account/forgot-password", "delivery-unavailable");
            }
        }

        return AccountRedirect("/account/forgot-password", "request-received");
    }

    private static async Task<IResult> ResetPasswordAsync(HttpContext context, UserManager<ApplicationUser> userManager)
    {
        var form = await context.Request.ReadFormAsync(context.RequestAborted);
        if (!TryReadActionParameters(form["user"].ToString(), form["token"].ToString(), out var userId, out var token))
        {
            return AccountRedirect("/account/reset-password", "invalid-link");
        }

        var password = form["password"].ToString();
        if (password != form["confirmPassword"].ToString() || string.IsNullOrWhiteSpace(password))
        {
            return AccountRedirect("/account/reset-password", "invalid-input", null, userId, token);
        }

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return AccountRedirect("/account/reset-password", "invalid-link");
        }

        var result = await userManager.ResetPasswordAsync(user, token, password);
        return AccountRedirect(result.Succeeded ? "/account/sign-in" : "/account/reset-password", result.Succeeded ? "password-reset" : "invalid-link");
    }

    private static IResult AccountRedirect(string path, string status, string? returnUrl = null, Guid? userId = null, string? token = null)
    {
        var query = new List<string> { $"status={Uri.EscapeDataString(status)}" };
        if (!string.IsNullOrWhiteSpace(returnUrl)) query.Add($"returnUrl={Uri.EscapeDataString(returnUrl)}");
        if (userId.HasValue) query.Add($"user={Uri.EscapeDataString(Encode(userId.Value.ToString()))}");
        if (!string.IsNullOrWhiteSpace(token)) query.Add($"token={Uri.EscapeDataString(Encode(token))}");
        return Results.LocalRedirect($"{path}?{string.Join("&", query)}");
    }

    private static string CreateActionLink(EmailDeliveryOptions settings, IHostEnvironment environment, string path, Guid userId, string token)
    {
        if (!Uri.TryCreate(settings.PublicBaseUrl, UriKind.Absolute, out var baseUri) ||
            (!environment.IsDevelopment() && baseUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("Email:PublicBaseUrl must be an absolute HTTPS URL outside Development.");
        }

        return new Uri(baseUri, $"{path}?user={Uri.EscapeDataString(Encode(userId.ToString()))}&token={Uri.EscapeDataString(Encode(token))}").ToString();
    }

    private static bool TryReadActionParameters(string encodedUserId, string encodedToken, out Guid userId, out string token)
    {
        userId = Guid.Empty;
        token = string.Empty;
        try
        {
            userId = Guid.Parse(Decode(encodedUserId));
            token = Decode(encodedToken);
            return !string.IsNullOrWhiteSpace(token);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static string Encode(string value) => WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(value));
    private static string Decode(string value) => Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(value));
    private static bool IsValidEmail(string value) => new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(value);
    private static string? GetSafeReturnUrl(string? returnUrl) =>
        !string.IsNullOrWhiteSpace(returnUrl) && returnUrl.StartsWith('/') && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\")
            ? returnUrl
            : null;
}

internal sealed class AccountEndpointLogCategory
{
}
