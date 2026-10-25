using Gradivo.Application.Identity;
using Gradivo.Infrastructure;
using Gradivo.Infrastructure.Identity;
using Gradivo.Web.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using Xunit;

namespace Gradivo.Infrastructure.IntegrationTests;

public sealed class IdentityPostgreSqlIntegrationTests
{
    [Fact]
    public async Task Confirmed_identity_user_uses_uuid_normalized_values_and_identity_password_hashing()
    {
        await using var fixture = await IdentityIntegrationFixture.CreateAsync();
        if (fixture is null)
        {
            return;
        }

        var user = await fixture.CreateUserAsync(emailConfirmed: true);
        var loadedUser = await fixture.FindUserAsync(user.Id);

        Assert.Equal(user.Id, loadedUser.Id);
        Assert.Equal(user.Email!.ToUpperInvariant(), loadedUser.NormalizedEmail);
        Assert.Equal(user.UserName!.ToUpperInvariant(), loadedUser.NormalizedUserName);
        Assert.NotNull(loadedUser.PasswordHash);
        Assert.Equal(7, loadedUser.Id.Version);
        Assert.True(await fixture.CheckPasswordAsync(loadedUser, "Gradivo!Integration2026"));
    }

    [Fact]
    public async Task Confirmed_user_provisions_one_learner_and_reuses_it()
    {
        await using var fixture = await IdentityIntegrationFixture.CreateAsync();
        if (fixture is null)
        {
            return;
        }

        var user = await fixture.CreateUserAsync(emailConfirmed: true);
        var first = await fixture.EnsureLearnerAsync(user.Id);
        var second = await fixture.EnsureLearnerAsync(user.Id);

        Assert.Equal(first.LearnerId, second.LearnerId);
        Assert.Equal(user.UserName, first.DisplayName);
    }

    [Fact]
    public async Task Unconfirmed_user_cannot_provision_a_learner()
    {
        await using var fixture = await IdentityIntegrationFixture.CreateAsync();
        if (fixture is null)
        {
            return;
        }

        var user = await fixture.CreateUserAsync(emailConfirmed: false);

        await Assert.ThrowsAsync<UnconfirmedIdentityUserException>(
            () => fixture.EnsureLearnerAsync(user.Id));
    }

    [Fact]
    public async Task Anonymous_access_cannot_provision_a_learner()
    {
        await using var fixture = await IdentityIntegrationFixture.CreateAsync();
        if (fixture is null)
        {
            return;
        }

        await Assert.ThrowsAsync<UnauthenticatedUserException>(fixture.EnsureLearnerWithoutUserAsync);
    }

    [Fact]
    public async Task Invalid_authenticated_identity_claim_is_rejected()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "not-a-guid")],
            authenticationType: "integration-test"));
        var accessor = new BlazorAuthenticatedUserAccessor(
            new StaticAuthenticationStateProvider(principal));

        await Assert.ThrowsAsync<InvalidAuthenticatedUserException>(
            () => accessor.GetRequiredUserIdAsync().AsTask());
    }

    [Fact]
    public async Task Provisioning_recovers_from_concurrent_creation()
    {
        await using var fixture = await IdentityIntegrationFixture.CreateAsync();
        if (fixture is null)
        {
            return;
        }

        var user = await fixture.CreateUserAsync(emailConfirmed: true);
        var learners = await Task.WhenAll(
            fixture.EnsureLearnerAsync(user.Id),
            fixture.EnsureLearnerAsync(user.Id));

        Assert.Equal(learners[0].LearnerId, learners[1].LearnerId);
    }

    [Fact]
    public async Task Authenticated_user_resolves_only_its_own_learner()
    {
        await using var fixture = await IdentityIntegrationFixture.CreateAsync();
        if (fixture is null)
        {
            return;
        }

        var firstUser = await fixture.CreateUserAsync(emailConfirmed: true);
        var secondUser = await fixture.CreateUserAsync(emailConfirmed: true);
        var firstLearner = await fixture.EnsureLearnerAsync(firstUser.Id);
        var secondLearner = await fixture.EnsureLearnerAsync(secondUser.Id);

        Assert.NotEqual(firstLearner.LearnerId, secondLearner.LearnerId);
        Assert.Equal(secondLearner, await fixture.GetExistingLearnerAsync(secondUser.Id));
    }

    private sealed class TestAuthenticatedUserAccessor : IAuthenticatedUserAccessor
    {
        public Guid? UserId { get; set; }

        public ValueTask<Guid> GetRequiredUserIdAsync() => UserId is Guid userId
            ? ValueTask.FromResult(userId)
            : ValueTask.FromException<Guid>(new UnauthenticatedUserException());
    }

    private sealed class StaticAuthenticationStateProvider(ClaimsPrincipal user)
        : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
            Task.FromResult(new AuthenticationState(user));
    }

    private sealed class IdentityIntegrationFixture : IAsyncDisposable
    {
        private const string ConnectionEnvironmentVariable = "GRADIVO_IDENTITY_INTEGRATION_CONNECTION";
        private readonly ServiceProvider provider;
        private readonly List<Guid> createdUserIds = [];

        private IdentityIntegrationFixture(ServiceProvider provider)
        {
            this.provider = provider;
        }

        public static Task<IdentityIntegrationFixture?> CreateAsync()
        {
            var connectionString = Environment.GetEnvironmentVariable(ConnectionEnvironmentVariable);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return Task.FromResult<IdentityIntegrationFixture?>(null);
            }

            var configuration = new ConfigurationManager
            {
                ["ConnectionStrings:GradivoDatabase"] = connectionString
            };
            var services = new ServiceCollection();
            services.AddInfrastructure(configuration);
            services.AddScoped<IAuthenticatedUserAccessor, TestAuthenticatedUserAccessor>();

            return Task.FromResult<IdentityIntegrationFixture?>(
                new IdentityIntegrationFixture(services.BuildServiceProvider()));
        }

        public async Task<ApplicationUser> CreateUserAsync(bool emailConfirmed)
        {
            using var scope = provider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var suffix = Guid.CreateVersion7().ToString("N");
            var user = new ApplicationUser
            {
                UserName = $"identity-{suffix}",
                Email = $"identity-{suffix}@example.test",
                EmailConfirmed = emailConfirmed
            };

            var result = await userManager.CreateAsync(user, "Gradivo!Integration2026");
            Assert.True(result.Succeeded, string.Join("; ", result.Errors.Select(error => error.Description)));
            createdUserIds.Add(user.Id);
            return user;
        }

        public async Task<ApplicationUser> FindUserAsync(Guid userId)
        {
            using var scope = provider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            return await userManager.FindByIdAsync(userId.ToString())
                ?? throw new InvalidOperationException("The created Identity user was not found.");
        }

        public async Task<bool> CheckPasswordAsync(ApplicationUser user, string password)
        {
            using var scope = provider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            return await userManager.CheckPasswordAsync(user, password);
        }

        public Task<AuthenticatedLearnerDto> EnsureLearnerAsync(Guid userId) =>
            WithLearnerServiceAsync(userId, service => service.EnsureLearnerAsync());

        public Task<AuthenticatedLearnerDto?> GetExistingLearnerAsync(Guid userId) =>
            WithLearnerServiceAsync(userId, service => service.GetExistingLearnerAsync());

        public async Task EnsureLearnerWithoutUserAsync()
        {
            using var scope = provider.CreateScope();
            await scope.ServiceProvider.GetRequiredService<IAuthenticatedLearnerService>()
                .EnsureLearnerAsync();
        }

        public async ValueTask DisposeAsync()
        {
            foreach (var userId in createdUserIds)
            {
                using var scope = provider.CreateScope();
                var gradivoDbContext = scope.ServiceProvider.GetRequiredService<Gradivo.Data.Generated.GradivoDbContext>();
                var learner = await gradivoDbContext.Learners.SingleOrDefaultAsync(item => item.IdentityUserId == userId);
                if (learner is not null)
                {
                    gradivoDbContext.Learners.Remove(learner);
                    await gradivoDbContext.SaveChangesAsync();
                }

                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var user = await userManager.FindByIdAsync(userId.ToString());
                if (user is not null)
                {
                    await userManager.DeleteAsync(user);
                }
            }

            await provider.DisposeAsync();
        }

        private async Task<T> WithLearnerServiceAsync<T>(
            Guid userId,
            Func<IAuthenticatedLearnerService, Task<T>> action)
        {
            using var scope = provider.CreateScope();
            scope.ServiceProvider.GetRequiredService<TestAuthenticatedUserAccessor>().UserId = userId;
            return await action(scope.ServiceProvider.GetRequiredService<IAuthenticatedLearnerService>());
        }
    }
}
