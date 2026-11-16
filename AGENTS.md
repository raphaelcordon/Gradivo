# Gradivo — Repository instructions for coding agents

These instructions apply to every coding task in this repository. Read the relevant existing source and documentation before editing. Follow the specific task's approved scope; do not implement adjacent roadmap items by default.

## Operating boundary (mandatory)

- **Repository file operations only:** read, create, modify, and delete repository files as needed for the requested task.
- **Do not execute commands or tools that execute commands.** In particular: no builds, tests, formatters, linters, shell scripts, database queries or resets, application startup, package installation, EF Core migrations/scaffolding, or other validation commands.
- **No Git operations:** do not stage, commit, push, branch, merge, or reset. The project owner handles all execution, verification, database operations, and Git changes.
- You may **write** tests and SQL scripts when explicitly in scope, but must not **run** them.
- Never claim code compiles, tests pass, or database changes work without owner-provided evidence. Report exactly what was changed and what remains unverified.
- Never include real credentials or secrets in tracked files.

## Project context

Gradivo is a language-competency assessment and diagnostic application, not a gamified language course or a formal CEFR certification service. The MVP assessment content is German A1.1 (36 questions: 18 multiple-choice, 18 fill-in-the-blank). Avoid unapproved product expansion.

- .NET 10 / C#, Blazor Interactive Server, PostgreSQL, EF Core with Npgsql, xUnit.
- Modular monolith: `src/Gradivo.Domain`, `src/Gradivo.Application`, `src/Gradivo.Data`, `src/Gradivo.Infrastructure`, `src/Gradivo.Web`.
- Domain: base types, enums, question configuration. Application: service contracts, DTOs, pure evaluation. Data: EF entities, `GradivoDbContext`, explicit Fluent API configurations. Infrastructure: PostgreSQL-backed services, Identity, dependency injection. Web: Blazor UI; do not duplicate answer evaluation in components.
- PostgreSQL SQL files under `database/schema` are the authoritative schema definition; reviewed content lives under `database/content`. EF Core migrations and reverse-engineering/scaffolding are **retired**. `Gradivo.Data` entities and `Configurations/*.cs` are hand-maintained; there is one configuration per public-schema entity. `GradivoIdentityDbContext` manages the separate `identity` schema.
- `database/apply.sh` is the local install/reset entry point. Never run it as an agent. Resetting data requires explicit owner action.
- Guest assessment and authenticated persistent assessment are distinct flows; do not change the guest flow unless explicitly requested.
- Authenticated assessments use learner ownership, immutable versioned JSONB question snapshots, server-side evaluation, at-most-one accepted attempt per assigned question, and transactional completion. Never expose correct-answer metadata or raw snapshots to unanswered learner-facing DTOs.
- Prefer mobile-first Blazor and Tailwind CSS for UI work; do not introduce Bootstrap. Respect Gradivo's approved brand/style documentation and existing components.

## Source precedence and scope

1. The current task and explicit owner decisions.
2. Current code, current SQL schema, and current tests.
3. Recently maintained implementation/iteration documents.
4. Older roadmaps and handoff documents (historical context, not automatically current).

Some older documents still mention scaffolded EF models, obsolete table counts, or early product positioning. **Do not restore superseded patterns.** Where sources conflict or the change would require a new schema/product decision, flag the discrepancy instead of guessing.

Read applicable `docs/` files and the relevant database README before editing a feature. Do not assume a historical iteration document is a description of currently implemented behaviour.

## Implementation and code quality

- Treat `.editorconfig` as the baseline. Aim for **120 characters per line**; wrap long signatures, LINQ queries, constructor calls, records, and object initializers. The limit is a readability target, not a reason to split URLs or literals awkwardly.
- Four spaces; Allman braces; one statement per line; use braces for control-flow bodies; meaningful whitespace between logical sections.
- Prefer clear, explicit naming and small cohesive methods over compressed one-liners or large abstractions. Keep Fluent API mappings grouped logically (table/checks, key, properties, audit fields, relationships, indexes).
- Follow existing architecture and conventions; do not add generic repositories, speculative abstractions, new packages, or unrelated refactors.
- Preserve public contracts, SQL constraints, authentication, and guest functionality unless the assignment requires changes. For persistence, maintain transaction, cancellation, ownership, and concurrency guarantees.
- Write focused tests for behaviour introduced or changed, using existing test conventions. Database integration tests must target an explicitly isolated/disposable PostgreSQL environment; never the ordinary `gradivo` development database.
- Do not manually edit generated outputs (for example, compiled Tailwind CSS) when an authoritative source file exists; edit the source instead.

## Definition of done and handoff

Before responding, check every requested deliverable and acceptance criterion against the files you edited. **Do not stop after only the first few changes and treat a progress report as completion.** If a real blocker prevents completion, identify the specific missing file, decision, or dependency. The inability to run commands is **not** a blocker to writing code, tests, or documentation.

Final handoff must state:

1. Files created/changed/deleted and the reason.
2. Requirements implemented and any intentionally deferred or blocked items.
3. Tests added or updated (not executed).
4. Specific manual build/test/database checks for the owner, if relevant.
5. Confirmation that **no commands, tests, builds, SQL operations, scaffolding, or Git operations were executed**.

Do not declare an iteration complete when its acceptance criteria remain unmet.
