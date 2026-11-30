# Gradivo

Gradivo is a language-competency assessment and diagnostic application. It helps learners identify
their current strengths and gaps through structured assessment evidence; it is not a gamified
language course or a formal CEFR certification service.

The current MVP focuses on German A1.1. Its reviewed assessment content contains 36 questions:
18 multiple-choice questions and 18 fill-in-the-blank questions.

# CS50

The YouTube video is available at: https://youtu.be/PAsNFZoY4oc <br/>
The Application: https://gradivolearn.ch/

## What it does

- Offers a guest assessment flow alongside authenticated learner accounts.
- Supports account registration, email confirmation, password recovery, email changes, and two-factor
  authentication through transactional Postmark email.
- Delivers authenticated assessments from immutable, versioned question snapshots.
- Evaluates answers on the server and records at most one accepted attempt per assigned question.
- Preserves learner ownership and transactional assessment completion.

Correct-answer metadata and raw question snapshots are never sent to an unanswered learner-facing
DTO.

## Technology

| Area | Implementation |
| --- | --- |
| Application | .NET 10, C#, Blazor Interactive Server |
| Persistence | PostgreSQL, EF Core, Npgsql |
| Authentication | ASP.NET Core Identity |
| Styling | Tailwind CSS |
| Email | Postmark |
| Production | Docker Compose, Nginx, Certbot / Let's Encrypt |
| CI/CD | GitHub Actions and Docker Hub |

## Architecture

Gradivo is a modular monolith with clear dependency boundaries:

```text
src/
├── Gradivo.Domain          Domain types, enums, and question configuration
├── Gradivo.Application     Contracts, DTOs, and pure assessment evaluation
├── Gradivo.Data            Hand-maintained EF Core entities and Fluent mappings
├── Gradivo.Infrastructure  PostgreSQL services, Identity, email, and DI
└── Gradivo.Web             Blazor UI, endpoints, and application startup
```

The web layer does not duplicate answer-evaluation rules. The application layer owns pure
evaluation; infrastructure owns persistence and external integrations.

## Database and content

PostgreSQL SQL scripts are the source of truth for the database contract. EF Core migrations and
reverse engineering are intentionally not used.

- `database/schema` contains the ordered structural schema scripts.
- `database/content` contains reviewed German A1.1 reference content.
- `database/apply.sh` is the local install/reset entry point.
- `database/README.md` explains the database-first workflow, configuration, and verification model.

Schema and content are distinct concerns. Structural scripts establish the public and `identity`
schemas; reviewed content is applied only after its content has been approved. See the
[database workflow](database/README.md),
[curriculum foundation](docs/04_German_A11_CurriculumFoundation.md), and
[question set](docs/05_German_A11_Questions.md).

## Local configuration

The application reads standard ASP.NET Core configuration. For local development, create the ignored
file `src/Gradivo.Web/appsettings.Development.json` with an Npgsql connection string:

```json
{
  "ConnectionStrings": {
    "GradivoDatabase": "Host=localhost;Port=5432;Database=gradivo;Username=...;Password=..."
  }
}
```

Do not commit credentials. Production configuration is supplied through environment variables,
including `ConnectionStrings__GradivoDatabase`, `Email__PublicBaseUrl`, and the
`PostmarkSettings__*` settings.

## Production deployment

Production runs on one Ubuntu VM with Docker Compose services for PostgreSQL, Gradivo, Nginx, and
Certbot. Persistent Docker volumes hold PostgreSQL data, ASP.NET Data Protection keys, Let's Encrypt
certificates, and the ACME webroot.

The workflow at `.github/workflows/deploy-production.yml` is intentionally manual-only. From GitHub,
open **Actions**, select **Deploy production**, then choose **Run workflow**. It builds and pushes an
immutable Docker image tag based on the selected commit SHA before deploying it.

Deployment requires the configured GitHub `production` environment secrets. No production secret is
stored in this repository. The deployment initializer uses the database admin account only to create
the database role, apply missing approved schema/content scripts, and grant privileges; the web
application receives only the database application account.

## Documentation
Not tracked in Git, I keep it local.

- [Curriculum read path](docs/03_CurriculumReadPath.md)
- [German A1.1 curriculum foundation](docs/04_German_A11_CurriculumFoundation.md)
- [German A1.1 questions](docs/05_German_A11_Questions.md)
- [Identity infrastructure](docs/06_IdentityInfrastructure.md)
- [Authenticated assessment database contract](docs/09_Iteration10A_AssessmentDatabaseContract.md)
- [Explicit EF Core persistence model](docs/10_ExplicitEfCorePersistenceModel.md)

## Tests

Unit and integration tests live under `tests`. Database integration tests must use an explicitly
isolated, disposable PostgreSQL environment—never an ordinary development or production database.

Refer to the relevant documentation before applying schema or content scripts, running validation,
or changing persistence contracts.
