# Database-first workflow

PostgreSQL SQL scripts are the Gradivo schema source of truth. Add schema changes as ordered files under `database/schema`; apply them to a local PostgreSQL database before reverse engineering. EF Core migrations are not used.

## Initial schema

Apply `database/schema/001_initial_schema.sql` to an empty PostgreSQL database. The script is transactional and intentionally not idempotent: each numbered script represents one recorded schema change and must be applied once.

Set `GRADIVO_DATABASE_URL` to an untracked local PostgreSQL connection URL, then apply the schema with fail-fast error handling:

```bash
psql "$GRADIVO_DATABASE_URL" -v ON_ERROR_STOP=1 -f database/schema/001_initial_schema.sql
```

For a clean-database validation, create an empty disposable database, apply the script, and verify the expected table count:

```bash
createdb gradivo_schema_validation
export GRADIVO_DATABASE_URL="postgresql://localhost/gradivo_schema_validation"
psql "$GRADIVO_DATABASE_URL" -v ON_ERROR_STOP=1 -f database/schema/001_initial_schema.sql
psql "$GRADIVO_DATABASE_URL" -Atc "SELECT count(*) FROM information_schema.tables WHERE table_schema = 'public';"
dropdb gradivo_schema_validation
```

The count is `15`. Adjust the connection URL or use PostgreSQL environment variables for local authentication; do not add credentials to repository files.

`GRADIVO_DATABASE_URL` uses PostgreSQL URI syntax for `psql`; it is not valid input for Npgsql or EF Core tooling.

## Configuration

`src/Gradivo.Web/appsettings.json` contains an intentionally empty `ConnectionStrings:GradivoDatabase` placeholder. Put the real local connection string in the ignored `src/Gradivo.Web/appsettings.Development.json`, for example:

```json
{
  "ConnectionStrings": {
    "GradivoDatabase": "Host=localhost;Database=gradivo;Username=...;Password=..."
  }
}
```

## Reverse engineering

`src/Gradivo.Data/CodeTemplates/EFCore/EntityType.t4` is based on the EF Core 10.0.2 entity template. It maps every current Gradivo table to its approved base class, omits inherited properties from generated declarations, and emits the agreed short-backed domain enums. Do not edit generated files to change those conventions.

The standard DbContext template remains in use because no DbContext-generation change is needed. The checked-in entity template is automatically discovered by EF Core from `CodeTemplates/EFCore`.

After applying every public Gradivo schema change, update `EntityType.t4` for new or renamed tables before scaffolding. The template intentionally fails for an unmapped table so an incomplete inheritance decision cannot silently enter generated code. Tables in the separate `identity` schema are not scaffolded and do not require template entries.

Run the following commands manually from the repository root after `001_initial_schema.sql` has been applied to the target local database:

```bash
dotnet tool restore
dotnet build
export GRADIVO_SCAFFOLD_CONNECTION='Host=localhost;Port=5432;Database=gradivo;Username=...;Password=...'
./database/scaffold.sh
dotnet build
```

`GRADIVO_SCAFFOLD_CONNECTION` must use Npgsql/ADO.NET key/value syntax. Do not assign `GRADIVO_DATABASE_URL` to it: `postgresql://...` URIs work with `psql`, but Npgsql rejects them before scaffolding begins. Shell quotes delimit the value and must not become part of it.

The first build is required because `database/scaffold.sh` invokes `dotnet ef` with `--no-build`; the second verifies the generated source. The expected generated entity classes inherit as follows:

| Base type | Entities |
| --- | --- |
| `PublishableBase` | `Language`, `LanguageLevel`, `GrammarTopic`, `VocabularyItem`, `VocabularyTopic`, `Question` |
| `AuditableBase` | `GrammarTopicLevel`, `VocabularyItemLevel` |
| `ArchivableBase` | `Learner` |
| `Base` | `LearnerLanguage`, `VocabularyItemTopic`, `QuestionLevel`, `QuestionGrammarTopic`, `QuestionVocabularyItem`, `QuestionAttempt` |

The generated declarations must not repeat the properties supplied by their base class. `LanguageLevel.CefrLevel`, `GrammarTopicLevel.LearningStatus`, `VocabularyItem.PartOfSpeech`, `VocabularyItemLevel.LearningStatus`, and `Question.QuestionType` are generated as the corresponding enums in `Gradivo.Domain.Enums` and continue to map to PostgreSQL `SMALLINT` columns.

`QuestionAttempt.AnsweredAtUtc` is generated as `DateTimeOffset`, matching the PostgreSQL `TIMESTAMPTZ` column and the UTC convention used by the base hierarchy. Re-scaffold after pulling this template update so the disposable generated entity adopts that type.

The script restores the repository-pinned `dotnet-ef` tool and generates only these disposable files:

| Generated output | Namespace |
| --- | --- |
| `src/Gradivo.Data/Generated/GradivoDbContext.cs` | `Gradivo.Data.Generated` |
| `src/Gradivo.Data/Generated/Entities/*.cs` | `Gradivo.Data.Generated.Entities` |

Keep manually maintained EF Core code under `src/Gradivo.Data/Configuration` and entity partial extensions under `src/Gradivo.Data/Extensions`. The scaffold command must never receive a real connection string from a tracked file.

## Runtime configuration and DI

`Gradivo.Web` is the only configuration source. Its `Program.cs` passes host configuration to `AddInfrastructure(builder.Configuration)`, which reads `ConnectionStrings:GradivoDatabase`, rejects a missing or empty value, and registers both database contexts through `UseNpgsql`. `GradivoDbContext` owns the generated public Gradivo schema; `GradivoIdentityDbContext` owns the manually maintained `identity` schema. Both use the same database connection and the standard scoped `AddDbContext` lifetime. Identity service, cookie, and authorization-policy details are documented in [`docs/06_IdentityInfrastructure.md`](../docs/06_IdentityInfrastructure.md); account pages and endpoints are intentionally deferred.

Put an Npgsql key/value connection string only in the ignored `src/Gradivo.Web/appsettings.Development.json`, for example:

```json
{
  "ConnectionStrings": {
    "GradivoDatabase": "Host=localhost;Port=5432;Database=gradivo;Username=...;Password=..."
  }
}
```

No connection string is placed in generated code, class libraries' configuration files, or tracked source.

## Identity database foundation

`database/schema/002_identity_schema.sql` creates the PostgreSQL `identity` schema and the seven standard ASP.NET Core Identity tables: `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserLogins`, and `AspNetUserTokens`. Identity owns credential and account-security data only; Gradivo learner profiles and assessment evidence remain in the public schema.

`database/schema/003_learner_identity_fk.sql` adds the optional one-to-one relationship from `public.learner.identity_user_id` to `identity."AspNetUsers"."Id"`. The existing unique `uq_learner_identity_user` constraint remains the one-to-one enforcement. The foreign key uses `ON DELETE RESTRICT`, preventing an Identity account from being deleted while it remains associated with a learner and its evidence.

Apply the ordered scripts exactly once after `001_initial_schema.sql`:

```bash
psql "$GRADIVO_DATABASE_URL" -v ON_ERROR_STOP=1 -f database/schema/002_identity_schema.sql
psql "$GRADIVO_DATABASE_URL" -v ON_ERROR_STOP=1 -f database/schema/003_learner_identity_fk.sql
```

Identity is deliberately excluded from Gradivo database reverse engineering. `database/scaffold.sh` explicitly passes `--schema public`, so the disposable `GradivoDbContext` and generated entities continue to contain only the public Gradivo schema. `GradivoIdentityDbContext` is manually maintained in `src/Gradivo.Infrastructure/Identity` and must not be generated or replaced by scaffolding. EF Core migrations are not used; the ordered SQL scripts remain the schema authority.

After the owner applies the scripts, use read-only verification queries:

```sql
SELECT schema_name
FROM information_schema.schemata
WHERE schema_name = 'identity';

SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'identity'
ORDER BY table_name;

SELECT table_name, column_name, data_type
FROM information_schema.columns
WHERE table_schema = 'identity'
  AND table_name IN ('AspNetUsers', 'AspNetRoles')
  AND column_name = 'Id';

SELECT conname, pg_get_constraintdef(oid)
FROM pg_constraint
WHERE conname IN ('fk_learner_identity_user', 'uq_learner_identity_user')
ORDER BY conname;

SELECT count(*) AS public_table_count
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_type = 'BASE TABLE';
```

The expected identity-table list has seven rows; the public table count remains 15. Inspect `pg_indexes` for the `UserNameIndex`, `RoleNameIndex`, `EmailIndex`, and Identity relationship indexes when reviewing the applied schema.

## JSONB strategy

The generated `Question.Configuration`, `QuestionAttempt.Response`, and `VocabularyItem.LexicalData` properties remain `string` values mapped to PostgreSQL `jsonb`. This preserves scaffold compatibility and avoids incompatible partial-property declarations.

`QuestionConfiguration` and `QuestionOption` provide the approved strongly typed representation for the stable question configuration envelope. Partial entity helpers serialize and deserialize that type. Question attempts and vocabulary lexical attributes intentionally use `JsonElement` helpers: both payloads remain extensible until question-processing and language-specific vocabulary requirements are implemented. No polymorphic persistence framework or custom JSONB converter is introduced.

## Manual runtime verification

After applying the schema, configuring the ignored development connection string, and re-scaffolding, run:

```bash
dotnet build
Database__VerifyConnectivityOnStartup=true dotnet run --project src/Gradivo.Web
```

Expected result: the application starts after resolving the scoped `GradivoDbContext`, initializing its EF Core model, and successfully opening a connection to `gradivo`. Stop the process after startup; no endpoint or UI action is required. Omit `Database__VerifyConnectivityOnStartup` for normal startup.

Likely failures are deliberate: an absent `ConnectionStrings:GradivoDatabase` value throws during service registration; an invalid connection string or unavailable PostgreSQL server throws during the opt-in connectivity check; a model or generated-code mismatch throws while the context initializes.

## Curriculum read-path verification

[`docs/03_CurriculumReadPath.md`](../docs/03_CurriculumReadPath.md) distinguishes database-free unit tests from the opt-in, read-only curriculum verification. Unit tests do not need PostgreSQL or connection-string configuration. The verification uses the existing configured development database and never creates a schema or modifies records.

## Reviewed content scripts

`database/content` contains reviewed reference content that is separate from structural schema scripts. Apply a content script only after content review and only to the intended existing database. [`docs/04_German_A11_CurriculumFoundation.md`](../docs/04_German_A11_CurriculumFoundation.md) describes the German A1.1 foundation; [`docs/05_German_A11_Questions.md`](../docs/05_German_A11_Questions.md) describes the proposed A1.1 questions and their manual verification.

## Base hierarchy

EF Core reverse engineering cannot infer the `Base`, `ArchivableBase`, `AuditableBase`, and `PublishableBase` hierarchy from the relational schema. C# partial declarations also cannot add a base type to a generated class.

The checked-in `src/Gradivo.Data/CodeTemplates/EFCore/EntityType.t4` assigns the base type from the schema dependency graph: `Language`, `LanguageLevel`, `GrammarTopic`, `VocabularyItem`, `VocabularyTopic`, and `Question` use `PublishableBase`; `GrammarTopicLevel` and `VocabularyItemLevel` use `AuditableBase`; `Learner` uses `ArchivableBase`; the remaining entities use `Base`.

The base classes are abstract and are neither `DbSet` properties nor explicitly configured entity types. EF Core therefore maps their inherited properties on each explicitly scaffolded concrete entity; it does not create a shared inheritance hierarchy, discriminator, or additional table. The generated mappings retain `ValueGeneratedNever()` for UUID keys, so `Base.Id = Guid.CreateVersion7()` remains application-owned. The template is a required prerequisite for generated entities. It avoids editing disposable scaffolded classes and keeps subsequent `./database/scaffold.sh` runs repeatable.
