using Gradivo.Web.Authentication;
using Gradivo.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace Gradivo.Infrastructure.IntegrationTests;

public sealed class AccountPasswordResetSecurityTests
{
    [Fact]
    public void DummyHashIsAcceptedByTheIdentityPasswordHasher()
    {
        var passwordHasher = new PasswordHasher<ApplicationUser>();

        var exception = Record.Exception(() =>
            AccountEndpointRouteBuilderExtensions.VerifyDummyPasswordHash(passwordHasher, "irrelevant candidate password"));

        Assert.Null(exception);
    }

    [Fact]
    public void UnknownAndIncorrectPasswordSignInsUseTheSamePublicFailureStatus()
    {
        Assert.Equal(
            AccountEndpointRouteBuilderExtensions.GetSignInFailureStatus(null),
            AccountEndpointRouteBuilderExtensions.GetSignInFailureStatus(SignInResult.Failed));
    }

    [Fact]
    public void LockedOutSignInKeepsItsDistinctLockoutStatus()
    {
        Assert.Equal("locked-out", AccountEndpointRouteBuilderExtensions.GetSignInFailureStatus(SignInResult.LockedOut));
    }

    [Fact]
    public void AccountRateLimitPoliciesUseDistinctNamedPolicies()
    {
        var policyNames = new[]
        {
            AccountRateLimitPolicies.Registration,
            AccountRateLimitPolicies.SignIn,
            AccountRateLimitPolicies.EmailRequest
        };

        Assert.All(policyNames, name => Assert.False(string.IsNullOrWhiteSpace(name)));
        Assert.Equal(policyNames.Length, policyNames.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void PasswordPolicyFailuresAreIdentifiedForTokenPreservation()
    {
        var errors = new[] { new IdentityError { Code = "PasswordTooShort" } };

        Assert.True(AccountEndpointRouteBuilderExtensions.ShouldPreserveResetToken(errors));
    }

    [Fact]
    public void InvalidTokensAreNotIdentifiedAsPasswordPolicyFailures()
    {
        var errors = new[] { new IdentityError { Code = "InvalidToken" } };

        Assert.False(AccountEndpointRouteBuilderExtensions.ShouldPreserveResetToken(errors));
    }
}
