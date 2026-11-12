# Account registration and authentication

Iteration 09C keeps account mutations outside an established Blazor Interactive Server circuit. The account pages render normal HTML forms and submit to minimal HTTP `POST` endpoints. This gives ASP.NET Core Identity a valid request/response lifecycle in which it can issue or clear its HTTP-only authentication cookie.

## Routes

| Page | Form endpoint | Purpose |
| --- | --- | --- |
| `/account/register` | `POST /account/actions/register` | Register an unconfirmed account and send a confirmation email. |
| `/account/sign-in` | `POST /account/actions/sign-in` | Sign in a confirmed account. |
| `/account/sign-out` | `POST /account/actions/sign-out` | Clear the Identity cookie. |
| `/account/confirm-email` | `POST /account/actions/confirm-email` | Confirm an account using an Identity token. |
| `/account/resend-confirmation` | `POST /account/actions/resend-confirmation` | Request a confirmation message without disclosing account state. |
| `/account/forgot-password` | `POST /account/actions/forgot-password` | Request password-reset instructions without disclosing account state. |
| `/account/reset-password` | `POST /account/actions/reset-password` | Reset a password using an Identity token. |

Every state-changing endpoint requires ASP.NET Core antiforgery validation. Return URLs are accepted only when they are local application paths. Registration, sign-in and password reset use `UserManager` and `SignInManager`; passwords and tokens are never implemented or stored by Gradivo code.

The account identity is intentionally separate from the `learner` record. Registration, confirmation and sign-in do not provision a learner, and no guest assessment response is persisted or imported.

## Email configuration

Account email is sent through the small `IAccountEmailSender` abstraction. The supplied SMTP implementation fails explicitly when delivery configuration is absent; it does not report an email as sent when it was not delivered.

For local development, run a local SMTP capture service such as Mailpit and configure development secrets or `appsettings.Development.json` with values equivalent to:

```json
{
  "Email": {
    "Host": "localhost",
    "Port": 1025,
    "UseSsl": false,
    "FromAddress": "no-reply@gradivo.local",
    "FromName": "Gradivo",
    "PublicBaseUrl": "https://localhost:<application-https-port>"
  }
}
```

Use the actual HTTPS port from the local launch profile. The SMTP capture inbox exposes messages only to the developer running that service. Do not use this configuration in production.

Production must supply an SMTP host, sender address and public HTTPS base URL using secure configuration. The production `PublicBaseUrl` must be absolute HTTPS. Credentials must be stored outside source control, for example in the deployment platform's secret store. A future provider-specific implementation can replace the SMTP sender without changing the account workflow.

## Security behaviour

- Identity's configured password policy, lockout policy, cookie settings and confirmation requirement remain authoritative.
- Confirmation and reset links contain URL-safe encoded Identity tokens. They are used only by their matching account page and are not logged by the workflow.
- Password-reset and confirmation-resend requests return account-neutral responses.
- Sign-in uses Identity's lockout-aware password check. A failed sign-in is presented generically; lockout receives a separate status message.
- The application header uses the existing authentication state provider only to display account state. It does not issue or remove cookies from an interactive circuit.
- Guest assessment routes remain anonymous and keep their existing in-memory lifecycle.

## Manual validation

1. Configure a local SMTP capture service and the `Email` configuration above.
2. Open `/account/register`, register a valid account and inspect the captured confirmation message.
3. Follow the email link, confirm the account, then sign in and verify the header displays the account email.
4. Verify an unconfirmed account cannot sign in, then use the resend page.
5. Submit the forgot-password form for both known and unknown addresses and verify the same browser response.
6. Reset the confirmed account's password using the captured email link, then sign in with the new password.
7. Sign out and verify the header returns to Sign in/Create account actions.
8. Submit each account form with a missing or altered antiforgery field and verify the server rejects it.
9. Start and complete a guest assessment before and after sign-in; verify no learner or question-attempt records are created by account actions.
