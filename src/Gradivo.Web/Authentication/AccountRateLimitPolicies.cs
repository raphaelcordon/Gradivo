using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Gradivo.Web.Authentication;

public static class AccountRateLimitPolicies
{
    public const string Registration = "account-registration";
    public const string SignIn = "account-sign-in";
    public const string EmailRequest = "account-email-request";

    public static IServiceCollection AddGradivoAccountRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(Registration, context => CreateLimiter(context, permitLimit: 5, window: TimeSpan.FromMinutes(10)));
            options.AddPolicy(SignIn, context => CreateLimiter(context, permitLimit: 10, window: TimeSpan.FromMinutes(5)));
            options.AddPolicy(EmailRequest, context => CreateLimiter(context, permitLimit: 3, window: TimeSpan.FromMinutes(15)));
        });

        return services;
    }

    private static RateLimitPartition<string> CreateLimiter(HttpContext context, int permitLimit, TimeSpan window) =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = window,
                QueueLimit = 0,
                AutoReplenishment = true
            });
}
