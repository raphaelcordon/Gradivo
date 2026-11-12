# Identity infrastructure

Iterations 09B through 09D prepare and harden Gradivo account functionality without adding learner history or persistent assessment attempts.

This document is reconciled with the Iteration 08 and 09A anonymous-assessment work: those guest flows remain public and in-memory. It supersedes the earlier future-tense notes for the 09B and 09C Identity/account work, which are now delivered.

## Ownership boundary

ASP.NET Core Identity establishes the authenticated account through `ApplicationUser` and the PostgreSQL `identity` schema. A `Learner` is a separate public-schema record that owns Gradivo assessment evidence. `learner.identity_user_id` is an optional, unique foreign key to `identity."AspNetUsers"."Id"`.

An Identity account does not automatically create a learner. `IAuthenticatedLearnerService` provisions a learner only when a future learner-specific workflow explicitly calls `EnsureLearnerAsync`. It requires a trusted authenticated user ID, confirms that the Identity account still exists and has a confirmed email address, then returns the existing learner or creates one with an application-generated UUIDv7 identifier.

The initial display name is the trusted Identity username, trimmed to the existing 150-character learner limit. It falls back to `Gradivo learner` only when no username is available. Password hashes, security stamps, token data, and other credentials are never copied to learner records.

## Identity registration and security defaults

`AddInfrastructure` registers Identity with `ApplicationUser`, `IdentityRole<Guid>`, `GradivoIdentityDbContext`, EF Core stores, the built-in password hasher, and default token providers. It configures:

- a 12-character password with upper-case, lower-case, digit, non-alphanumeric, and four unique-character requirements;
- lockout after five failures for fifteen minutes;
- unique email addresses;
- confirmed email required for Identity sign-in and learner eligibility;
- a 24-hour data-protection token lifespan;
- security-stamp validation every 30 minutes; and
- the secure, HTTP-only `Gradivo.Identity` cookie with `SameSite=Lax`, a 14-day sliding expiry, and `SecurePolicy=Always`; and
- fixed-window, client-IP rate limits on registration (5 per 10 minutes), sign-in (10 per 5 minutes), and confirmation-resend/password-recovery requests (3 per 15 minutes).

`SecurePolicy=Always` intentionally requires the HTTPS launch profile in local development. No development HTTP or email-confirmation bypass is configured. Email delivery and account pages are Iteration 09C work.

## Blazor Interactive Server

`IAuthenticatedUserAccessor` is an application-facing contract returning only a `Guid`. The Web implementation resolves the ID from `AuthenticationStateProvider`, not a browser-submitted value or `IHttpContextAccessor`. This supports authenticated interactive circuits where a conventional HTTP context is not available.

Authentication cookies must still be issued or removed through an HTTP request/response endpoint or established Identity account flow. Interactive components must not attempt to write cookies directly.

`ConfirmedAccount` is an authorization policy for future learner-specific routes. It requires both an authenticated principal and a live Identity user whose email remains confirmed. Existing public guest routes have no authorization requirement.

## Concurrency and persistence

Learner provisioning relies on `uq_learner_identity_user`. On the exact PostgreSQL unique-violation for that constraint, the service reloads the learner created by the concurrent request. Other persistence exceptions are not caught or suppressed.

The public guest assessment remains in-memory and does not invoke learner provisioning or write `question_attempt` records.

## Integration tests

`Gradivo.Infrastructure.IntegrationTests` is separate from the database-free Application unit tests. It never creates a schema, runs migrations, or calls `EnsureCreated`.

Set `GRADIVO_IDENTITY_INTEGRATION_CONNECTION` only to a disposable PostgreSQL database that already has Gradivo scripts `001`, `002`, and `003` applied. When the variable is absent, the integration test methods return without exercising PostgreSQL. The fixture creates uniquely prefixed test users and removes their learners before deleting those users during cleanup.

Iteration 09C delivered the HTTP account endpoints, email delivery, confirmation flows, and sign-out behavior. Iteration 09D adds account-abuse resistance and does not issue cookies from an established Blazor circuit.
