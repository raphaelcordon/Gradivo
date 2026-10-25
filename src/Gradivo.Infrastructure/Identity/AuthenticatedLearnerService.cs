using Gradivo.Application.Identity;
using Gradivo.Data.Generated;
using Gradivo.Data.Generated.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Gradivo.Infrastructure.Identity;

internal sealed class AuthenticatedLearnerService(
    GradivoDbContext gradivoDbContext,
    GradivoIdentityDbContext identityDbContext,
    IAuthenticatedUserAccessor authenticatedUserAccessor) : IAuthenticatedLearnerService
{
    public async Task<AuthenticatedLearnerDto?> GetExistingLearnerAsync(
        CancellationToken cancellationToken = default)
    {
        var identityUserId = await authenticatedUserAccessor.GetRequiredUserIdAsync();
        await EnsureConfirmedIdentityUserAsync(identityUserId, cancellationToken);

        return await FindLearnerAsync(identityUserId, cancellationToken);
    }

    public async Task<AuthenticatedLearnerDto> EnsureLearnerAsync(
        CancellationToken cancellationToken = default)
    {
        var identityUserId = await authenticatedUserAccessor.GetRequiredUserIdAsync();
        var identityUser = await EnsureConfirmedIdentityUserAsync(identityUserId, cancellationToken);

        var existingLearner = await FindLearnerAsync(identityUserId, cancellationToken);
        if (existingLearner is not null)
        {
            return existingLearner;
        }

        var learner = new Learner
        {
            Id = Guid.CreateVersion7(),
            IdentityUserId = identityUserId,
            DisplayName = InitialDisplayName(identityUser),
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        gradivoDbContext.Learners.Add(learner);

        try
        {
            await gradivoDbContext.SaveChangesAsync(cancellationToken);
            return ToDto(learner);
        }
        catch (DbUpdateException exception) when (IsLearnerIdentityUniqueViolation(exception))
        {
            gradivoDbContext.Entry(learner).State = EntityState.Detached;

            var concurrentLearner = await FindLearnerAsync(identityUserId, cancellationToken);
            if (concurrentLearner is not null)
            {
                return concurrentLearner;
            }

            throw;
        }
    }

    private async Task<ApplicationUser> EnsureConfirmedIdentityUserAsync(
        Guid identityUserId,
        CancellationToken cancellationToken)
    {
        var identityUser = await identityDbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(user => user.Id == identityUserId, cancellationToken)
            ?? throw new IdentityUserNotFoundException();

        if (!identityUser.EmailConfirmed)
        {
            throw new UnconfirmedIdentityUserException();
        }

        return identityUser;
    }

    private Task<AuthenticatedLearnerDto?> FindLearnerAsync(
        Guid identityUserId,
        CancellationToken cancellationToken) =>
        gradivoDbContext.Learners
            .AsNoTracking()
            .Where(learner => learner.IdentityUserId == identityUserId)
            .Select(learner => new AuthenticatedLearnerDto(learner.Id, learner.DisplayName))
            .SingleOrDefaultAsync(cancellationToken);

    private static bool IsLearnerIdentityUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "uq_learner_identity_user"
        };

    private static string InitialDisplayName(ApplicationUser identityUser)
    {
        var candidate = identityUser.UserName?.Trim();
        return string.IsNullOrWhiteSpace(candidate)
            ? "Gradivo learner"
            : candidate[..Math.Min(candidate.Length, 150)];
    }

    private static AuthenticatedLearnerDto ToDto(Learner learner) =>
        new(learner.Id, learner.DisplayName);
}
