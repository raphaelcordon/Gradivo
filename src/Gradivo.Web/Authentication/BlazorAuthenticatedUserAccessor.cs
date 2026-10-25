using System.Security.Claims;
using Gradivo.Application.Identity;
using Microsoft.AspNetCore.Components.Authorization;

namespace Gradivo.Web.Authentication;

public sealed class BlazorAuthenticatedUserAccessor(
    AuthenticationStateProvider authenticationStateProvider) : IAuthenticatedUserAccessor
{
    public async ValueTask<Guid> GetRequiredUserIdAsync()
    {
        var user = (await authenticationStateProvider.GetAuthenticationStateAsync()).User;
        if (user.Identity?.IsAuthenticated != true)
        {
            throw new UnauthenticatedUserException();
        }

        var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userId, out var identityUserId)
            ? identityUserId
            : throw new InvalidAuthenticatedUserException();
    }
}
