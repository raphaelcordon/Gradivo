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
    // Generated once with PasswordHasher<ApplicationUser>.HashPassword and kept fixed for unknown-account work.
    private const string DummyPasswordHash = "AQAAAAIAAYagAAAAEHymMhJ1P3MFevEk7MoRPruzaa30twSAl2egtzUGf2ddusYICIRoEv04xqJ50GM0kw==";

    public static IEndpointRouteBuilder MapGradivoAccountEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/account/actions/register", RegisterAsync)
            .WithMetadata(new RequireAntiforgeryTokenAttribute())
            .RequireRateLimiting(AccountRateLimitPolicies.Registration);
        endpoints.MapPost("/account/actions/sign-in", SignInAsync)
            .WithMetadata(new RequireAntiforgeryTokenAttribute())
            .RequireRateLimiting(AccountRateLimitPolicies.SignIn);
        endpoints.MapPost("/account/actions/sign-out", SignOutAsync).WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoints.MapPost("/account/actions/resend-confirmation", ResendConfirmationAsync)
            .WithMetadata(new RequireAntiforgeryTokenAttribute())
            .RequireRateLimiting(AccountRateLimitPolicies.EmailRequest);
        endpoints.MapPost("/account/actions/confirm-email", ConfirmEmailAsync).WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoints.MapPost("/account/actions/forgot-password", ForgotPasswordAsync)
            .WithMetadata(new RequireAntiforgeryTokenAttribute())
            .RequireRateLimiting(AccountRateLimitPolicies.EmailRequest);
        endpoints.MapPost("/account/actions/reset-password", ResetPasswordAsync).WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoints.MapPost("/account/actions/change-email", ChangeEmailAsync)
            .WithMetadata(new RequireAntiforgeryTokenAttribute())
            .RequireAuthorization()
            .RequireRateLimiting(AccountRateLimitPolicies.EmailRequest);
        endpoints.MapPost("/account/actions/confirm-email-change", ConfirmEmailChangeAsync)
            .WithMetadata(new RequireAntiforgeryTokenAttribute());
        endpoints.MapPost("/account/actions/change-password", ChangePasswordAsync)
            .WithMetadata(new RequireAntiforgeryTokenAttribute())
            .RequireAuthorization();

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
            // A duplicate address must be indistinguishable from a successful registration request.
            return AccountRedirect(
                "/account/sign-in",
                result.Errors.Any(error => error.Code.Contains("Duplicate", StringComparison.OrdinalIgnoreCase))
                    ? "registration-complete"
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
                $"Confirm your Gradivo account: {link}",
                AccountEmailTemplateKeys.IdentityEmailVerifyEn,
                new Dictionary<string, object?> { ["actionUrl"] = link }), CancellationToken.None);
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
        SignInManager<ApplicationUser> signInManager,
        IPasswordHasher<ApplicationUser> passwordHasher)
    {
        var form = await context.Request.ReadFormAsync(context.RequestAborted);
        var email = form["email"].ToString().Trim();
        var password = form["password"].ToString();
        var returnUrl = GetSafeReturnUrl(form["returnUrl"].ToString());

        var user = IsValidEmail(email) ? await userManager.FindByEmailAsync(email) : null;
        if (user is null)
        {
            _ = VerifyDummyPasswordHash(passwordHasher, password);
            return AccountRedirect("/account/sign-in", GetSignInFailureStatus(null), returnUrl);
        }

        var result = await signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            return Results.LocalRedirect(returnUrl ?? "/overview");
        }

        return AccountRedirect("/account/sign-in", GetSignInFailureStatus(result), returnUrl);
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
                    $"Confirm your Gradivo account: {link}",
                    AccountEmailTemplateKeys.IdentityEmailVerifyEn,
                    new Dictionary<string, object?> { ["actionUrl"] = link }), CancellationToken.None);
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
                    $"Reset your Gradivo password: {link}",
                    AccountEmailTemplateKeys.IdentityPasswordResetEn,
                    new Dictionary<string, object?> { ["actionUrl"] = link }), CancellationToken.None);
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
        if (result.Succeeded)
        {
            return AccountRedirect("/account/sign-in", "password-reset");
        }

        if (ShouldPreserveResetToken(result.Errors))
        {
            return AccountRedirect("/account/reset-password", "password-rejected", null, userId, token);
        }

        return AccountRedirect("/account/reset-password", "invalid-link");
    }

    private static async Task<IResult> ChangeEmailAsync(
        HttpContext context,
        UserManager<ApplicationUser> userManager,
        IAccountEmailSender emailSender,
        IOptions<EmailDeliveryOptions> emailOptions,
        IHostEnvironment environment,
        ILogger<AccountEndpointLogCategory> logger)
    {
        var user = await userManager.GetUserAsync(context.User);
        if (user is null)
        {
            return Results.Challenge();
        }

        var form = await context.Request.ReadFormAsync(context.RequestAborted);
        var newEmail = form["email"].ToString().Trim();
        if (!IsValidEmail(newEmail) || string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
        {
            return AccountRedirect("/account/settings", "invalid-email-change");
        }

        try
        {
            var token = await userManager.GenerateChangeEmailTokenAsync(user, newEmail);
            var link = CreateChangeEmailLink(emailOptions.Value, environment, user.Id, newEmail, token);
            await emailSender.SendAsync(new AccountEmailMessage(
                newEmail,
                "Confirm your new Gradivo email address",
                $"<p>Confirm your new email address by selecting <a href=\"{HtmlEncoder.Default.Encode(link)}\">Confirm email change</a>.</p>",
                $"Confirm your new Gradivo email address: {link}",
                AccountEmailTemplateKeys.IdentityEmailChangeConfirmEn,
                new Dictionary<string, object?> { ["actionUrl"] = link, ["newEmail"] = newEmail }), CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Email-change confirmation delivery failed");
            return AccountRedirect("/account/settings", "delivery-unavailable");
        }

        return AccountRedirect("/account/settings", "email-change-requested");
    }

    private static async Task<IResult> ConfirmEmailChangeAsync(
        HttpContext context,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<AccountEndpointLogCategory> logger)
    {
        var form = await context.Request.ReadFormAsync(context.RequestAborted);
        if (!TryReadActionParameters(form["user"].ToString(), form["token"].ToString(), out var userId, out var token))
        {
            return AccountRedirect("/account/settings", "invalid-email-change-link");
        }

        var newEmail = form["email"].ToString().Trim();
        if (!IsValidEmail(newEmail))
        {
            return AccountRedirect("/account/settings", "invalid-email-change-link");
        }

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return AccountRedirect("/account/settings", "invalid-email-change-link");
        }

        var result = await userManager.ChangeEmailAsync(user, newEmail, token);
        if (!result.Succeeded)
        {
            logger.LogWarning("Identity rejected an email-change token. Error codes: {ErrorCodes}", string.Join(", ", result.Errors.Select(error => error.Code)));
            return AccountRedirect("/account/settings", "invalid-email-change-link");
        }

        await userManager.SetUserNameAsync(user, newEmail);
        await signInManager.RefreshSignInAsync(user);
        return AccountRedirect("/account/settings", "email-changed");
    }

    private static async Task<IResult> ChangePasswordAsync(
        HttpContext context,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        var user = await userManager.GetUserAsync(context.User);
        if (user is null)
        {
            return Results.Challenge();
        }

        var form = await context.Request.ReadFormAsync(context.RequestAborted);
        var currentPassword = form["currentPassword"].ToString();
        var newPassword = form["newPassword"].ToString();
        var confirmPassword = form["confirmPassword"].ToString();
        if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword) || newPassword != confirmPassword)
        {
            return AccountRedirect("/account/settings", "invalid-password-change");
        }

        var result = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
        {
            return AccountRedirect("/account/settings", IsPasswordPolicyFailure(result.Errors) ? "password-rejected" : "invalid-password-change");
        }

        await signInManager.RefreshSignInAsync(user);
        return AccountRedirect("/account/settings", "password-changed");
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

    private static string CreateChangeEmailLink(EmailDeliveryOptions settings, IHostEnvironment environment, Guid userId, string email, string token)
    {
        var actionLink = CreateActionLink(settings, environment, "/account/confirm-email-change", userId, token);
        return $"{actionLink}&email={Uri.EscapeDataString(email)}";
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
    internal static PasswordVerificationResult VerifyDummyPasswordHash(
        IPasswordHasher<ApplicationUser> passwordHasher,
        string password) =>
        passwordHasher.VerifyHashedPassword(new ApplicationUser(), DummyPasswordHash, password);
    internal static string GetSignInFailureStatus(SignInResult? result) =>
        result?.IsLockedOut == true ? "locked-out" : "sign-in-failed";
    internal static bool ShouldPreserveResetToken(IEnumerable<IdentityError> errors) =>
        IsPasswordPolicyFailure(errors);
    internal static bool IsPasswordPolicyFailure(IEnumerable<IdentityError> errors) =>
        errors.Any(error => error.Code.StartsWith("Password", StringComparison.Ordinal));
    private static bool IsValidEmail(string value) => new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(value);
    private static string? GetSafeReturnUrl(string? returnUrl) =>
        !string.IsNullOrWhiteSpace(returnUrl) && returnUrl.StartsWith('/') && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\")
            ? returnUrl
            : null;
}

internal sealed class AccountEndpointLogCategory
{
}
