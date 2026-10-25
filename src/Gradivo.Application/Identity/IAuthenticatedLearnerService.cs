namespace Gradivo.Application.Identity;

public interface IAuthenticatedLearnerService
{
    Task<AuthenticatedLearnerDto?> GetExistingLearnerAsync(
        CancellationToken cancellationToken = default);

    Task<AuthenticatedLearnerDto> EnsureLearnerAsync(
        CancellationToken cancellationToken = default);
}

public sealed record AuthenticatedLearnerDto(Guid LearnerId, string DisplayName);

public sealed class UnconfirmedIdentityUserException()
    : InvalidOperationException("A confirmed email address is required for learner functionality.");

public sealed class IdentityUserNotFoundException()
    : InvalidOperationException("The authenticated account no longer exists.");
