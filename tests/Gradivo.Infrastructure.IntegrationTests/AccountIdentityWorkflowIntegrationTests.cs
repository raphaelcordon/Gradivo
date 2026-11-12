using Gradivo.Infrastructure;
using Gradivo.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Gradivo.Infrastructure.IntegrationTests;

public sealed class AccountIdentityWorkflowIntegrationTests
{
    [Fact]
    public async Task Confirmed_account_can_use_identity_confirmation_and_password_reset_tokens()
    {
        await using var fixture = await IdentityFixture.TryCreateAsync();
        if (fixture is null) return;

        var email = $"account-workflow-{Guid.NewGuid():N}@example.test";
        var user = new ApplicationUser { UserName = email, Email = email };

        try
        {
            var createResult = await fixture.Users.CreateAsync(user, "Valid!Password123");
            Assert.True(createResult.Succeeded);
            Assert.NotEqual(Guid.Empty, user.Id);

            var duplicate = new ApplicationUser { UserName = email, Email = email };
            var duplicateResult = await fixture.Users.CreateAsync(duplicate, "Valid!Password123");
            Assert.False(duplicateResult.Succeeded);

            var confirmationToken = await fixture.Users.GenerateEmailConfirmationTokenAsync(user);
            Assert.True((await fixture.Users.ConfirmEmailAsync(user, confirmationToken)).Succeeded);
            Assert.True(user.EmailConfirmed);

            Assert.False((await fixture.Users.ConfirmEmailAsync(user, "invalid-token")).Succeeded);

            var resetToken = await fixture.Users.GeneratePasswordResetTokenAsync(user);
            Assert.True((await fixture.Users.ResetPasswordAsync(user, resetToken, "Replacement!Password123")).Succeeded);
            Assert.True(await fixture.Users.CheckPasswordAsync(user, "Replacement!Password123"));
            Assert.False((await fixture.Users.ResetPasswordAsync(user, "invalid-token", "Another!Password123")).Succeeded);
        }
        finally
        {
            await fixture.RemoveUserAsync(user.Id);
        }
    }

    [Fact]
    public async Task Password_failures_follow_the_configured_lockout_policy()
    {
        await using var fixture = await IdentityFixture.TryCreateAsync();
        if (fixture is null) return;

        var email = $"account-lockout-{Guid.NewGuid():N}@example.test";
        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };

        try
        {
            Assert.True((await fixture.Users.CreateAsync(user, "Valid!Password123")).Succeeded);

            for (var count = 0; count < 5; count++)
            {
                await fixture.Users.AccessFailedAsync(user);
            }

            Assert.True(await fixture.Users.IsLockedOutAsync(user));
        }
        finally
        {
            await fixture.RemoveUserAsync(user.Id);
        }
    }

    private sealed class IdentityFixture : IAsyncDisposable
    {
        private readonly ServiceProvider _services;
        private readonly IServiceScope _scope;
        private readonly GradivoIdentityDbContext _context;

        private IdentityFixture(ServiceProvider services, IServiceScope scope)
        {
            _services = services;
            _scope = scope;
            _context = scope.ServiceProvider.GetRequiredService<GradivoIdentityDbContext>();
            Users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        }

        public UserManager<ApplicationUser> Users { get; }

        public static Task<IdentityFixture?> TryCreateAsync()
        {
            var connectionString = Environment.GetEnvironmentVariable("GRADIVO_IDENTITY_INTEGRATION_CONNECTION");
            if (string.IsNullOrWhiteSpace(connectionString)) return Task.FromResult<IdentityFixture?>(null);

            var configuration = new ConfigurationManager
            {
                ["ConnectionStrings:GradivoDatabase"] = connectionString
            };
            var services = new ServiceCollection();
            services.AddInfrastructure(configuration);
            var provider = services.BuildServiceProvider();
            return Task.FromResult<IdentityFixture?>(new IdentityFixture(provider, provider.CreateScope()));
        }

        public async Task RemoveUserAsync(Guid id)
        {
            var user = await _context.Users.SingleOrDefaultAsync(candidate => candidate.Id == id);
            if (user is null) return;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            _scope.Dispose();
            await _services.DisposeAsync();
        }
    }
}
