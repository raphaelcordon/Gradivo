using Microsoft.AspNetCore.Authorization;

namespace Gradivo.Infrastructure.Identity;

public sealed class ConfirmedEmailRequirement : IAuthorizationRequirement;

public static class GradivoAuthorizationPolicies
{
    public const string ConfirmedAccount = "ConfirmedAccount";
}
