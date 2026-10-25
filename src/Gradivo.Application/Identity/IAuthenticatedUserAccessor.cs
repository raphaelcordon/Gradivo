namespace Gradivo.Application.Identity;

public interface IAuthenticatedUserAccessor
{
    ValueTask<Guid> GetRequiredUserIdAsync();
}

public sealed class UnauthenticatedUserException()
    : InvalidOperationException("An authenticated user is required.");

public sealed class InvalidAuthenticatedUserException()
    : InvalidOperationException("The authenticated user identifier is invalid.");
