# Gradivo — Project Context

**Status:** Living repository orientation document  
**Updated:** 2026-11-15  
**Audience:** Project owner, ChatGPT, Codex, and future contributors

> This file summarizes established direction. For the active task, read
> [`CurrentIteration.md`](CurrentIteration.md) and the repository-root `AGENTS.md`.
> If this document conflicts with the current repository code or SQL, investigate the
> difference; do not reinstate superseded implementations.

## Product purpose

Gradivo is a structured **language-competency assessment and diagnostic application**.
It aims to help adult learners understand what is expected at a curriculum stage, what
their answers demonstrate, where gaps exist, and what to work on next. It is not primarily
a gamified language course or a formal CEFR certification service.

The proof of concept focuses on **German A1.1**, a curriculum subdivision associated
with CEFR **A1**. This is **not** a validated, comprehensive CEFR assessment. The
initial reviewed content contains nine grammar topics and **12 questions**: six
multiple-choice and six fill-in-the-blank. Do not silently expand the content scope.

The data model anticipates additional languages, levels, topics and question types,
but future support is not authorization to implement them during the current iteration.
Interface language and target language are conceptually distinct.

## Technology and solution

- **Runtime:** .NET 10 / C#
- **Frontend:** Blazor Interactive Server; mobile-first Tailwind CSS, without Bootstrap
- **Data store:** PostgreSQL, using EF Core and Npgsql
- **Authentication:** ASP.NET Core Identity with a separate PostgreSQL `identity` schema
- **Testing:** xUnit; database-backed coverage requires an explicitly isolated database
- **Shape:** Single deployable modular monolith, with clear project boundaries

| Project | Responsibility |
| --- | --- |
| `src/Gradivo.Domain` | Base types, enums, and question configuration |
| `src/Gradivo.Application` | Application contracts, DTOs, and pure answer evaluation |
| `src/Gradivo.Data` | Hand-maintained EF entities, `GradivoDbContext`, Fluent API mappings |
| `src/Gradivo.Infrastructure` | PostgreSQL-backed services, Identity integration, DI |
| `src/Gradivo.Web` | Blazor UI, HTTP composition, presentation |

Web should consume Application services, not reimplement assessment rules or
depend directly on EF entities. Avoid generic repository or unit-of-work wrappers
that simply reproduce EF Core functionality.

## Persistence: current, approved approach

**SQL-first, hand-maintained EF Core mappings.**

- `database/schema/` contains authoritative DDL.
- `database/content/` contains reviewed reference/curriculum content.
- `database/apply.sh` installs the scripts in order on a clean database,
  applies known additive schema upgrades to a recognized existing Gradivo
  baseline, and supports an explicit **Development-only** database reset.
  Only the project owner executes it.
- **No EF Core migrations or reverse engineering/scaffolding.** Older handoff files
  describe scaffolding, but that process was retired in Iteration 10A.1.
- `GradivoDbContext` maps **18 public-schema tables**, with a dedicated
  `IEntityTypeConfiguration<T>` per entity.
- `GradivoIdentityDbContext` maps **7 Identity tables** in `identity`.
- Both contexts use the configured PostgreSQL database; `Gradivo.Web` is the
  application configuration source.
- JSONB fields store variable configuration, assessment snapshots, responses,
  and lexical data; relational ownership stays relational.
- Domain enums map to PostgreSQL `SMALLINT` where specified.
- IDs are generally application-generated UUIDv7; timestamps are UTC.
- Do not check in database credentials or local connection strings.

### Database installation order

1. `database/schema/001_initial_schema.sql`
2. `database/schema/002_identity_schema.sql`
3. `database/schema/003_learner_identity_fk.sql`
4. `database/schema/004_learner_vocabulary_inventory.sql`
5. `database/content/001_german_a11_foundation.sql`
6. `database/content/002_german_a11_questions.sql`
7. `database/content/003_german_a11_vocabulary.sql`

The project owner verified a local clean installation with **17 public tables,
7 Identity tables, and 6 questions of each implemented type**. These counts verify
the installed structure/content, not every EF mapping or runtime transaction.

## Curriculum and evaluation

- `language_level` stores internal subdivisions (for example, A1.1) and their
  CEFR association; subdivisions are not C# enums.
- Grammar concepts and vocabulary items may be related to multiple levels.
- Source `question` records are reusable authoring templates.
- Existing executable types: `MultipleChoice = 1`, `FillBlank = 2`.
  `FreeText = 3` and `Translation = 4` are reserved, not implemented graders.
- The Application-layer `IQuestionEvaluator` evaluates answers independently
  of PostgreSQL; UI must not duplicate scoring.
- The guest assessment remains a distinct, non-persistent flow using
  `IAssessmentQuestionService`. Do not change it when working on authenticated
  persistent assessments unless explicitly requested.

## Authenticated assessment design

The persistent assessment data model, introduced in Iteration 10A, uses:

```text
learner
  └── assessment_session
        └── assessment_session_question (immutable JSONB snapshot)
              └── question_attempt (at most one accepted attempt)
```

- An active session is unique per learner and language level.
- Session status values are `InProgress = 1`, `Completed = 2`, `Abandoned = 3`.
- Assignments have deterministic sequence order and an optional link to the
  mutable source template.
- Snapshot version 1 stores the question type, prompt, full evaluator
  configuration, explanation, source identity and diagnostic topic metadata.
- Existing sessions must be graded against their **saved snapshot**, not the
  current source question.
- Correct answers and accepted-answer lists must stay server-side; learner DTOs
  must not expose raw snapshots or answer keys.
- Session reads and writes must enforce the authenticated learner's ownership.
- First accepted attempts are immutable. Repeated submissions return the
  persisted outcome without accepting a replacement answer.
- Final attempt persistence and completion must be transactionally consistent.
- Guest results are not automatically imported into authenticated history.

The service foundation and concurrency hardening are **in progress**.
See [`CurrentIteration.md`](CurrentIteration.md) for unfinished requirements.
Do not interpret this design section as proof that every invariant has been tested.

## UI and visual direction

The user-facing UI is **mobile-first**, minimal and monochromatic, with
approved Gradivo brand assets and a Space Grotesk typography direction.
Tailwind CSS is used without Bootstrap. Consult the maintained frontend and
brand guidelines before changing UI. Avoid copying code or assets from the
external WordPress design reference. Iteration 10B.1 does **not** include UI work.

## Engineering and collaboration rules

- The **project owner**, not Codex, executes builds, tests, SQL, local scripts,
  formatters and all Git operations.
- Codex may read, create, edit and delete repository files within assigned scope;
  it must never run commands, database operations or Git operations.
- Treat `.editorconfig` as formatting guidance. Target 120-character C# lines,
  four-space indentation, Allman braces and human-readable multiline LINQ,
  record declarations and Fluent API configurations.
- Implement a bounded assignment completely, including tests/docs requested in
  scope, before reporting; do not present a partial result as accepted.
- Tests involving database resets or concurrent transactions must use an
  explicitly configured disposable PostgreSQL environment, never the ordinary
  `gradivo` development database.

The complete standing agent instructions live in [`../AGENTS.md`](../AGENTS.md).
The current implementation task is tracked in [`CurrentIteration.md`](CurrentIteration.md).

## Source precedence and historical documents

1. Current owner-approved task and decisions.
2. Current repository code, SQL schema, and tests.
3. Most recently maintained implementation documents.
4. Older roadmaps, project reports, and iteration handoffs for historical context.

In particular, older documents may mention a **15-table public schema**,
generated EF models, or an earlier project stage. These are superseded by the
18-table SQL-first hand-maintained architecture.

Useful existing references, when present in the repository, include:

- `database/README.md`
- `docs/07_Iteration10_AssessmentPersistence_Scope.md`
- `docs/09_Iteration10A_AssessmentDatabaseContract.md`
- `docs/10_ExplicitEfCorePersistenceModel.md`
- `docs/11_Iteration10B_PersistentAssessmentServices.md`
- Current frontend/brand identity documentation

Always check actual paths in the repository instead of assuming exported
source filenames match repository filenames.
