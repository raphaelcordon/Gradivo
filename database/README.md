# Database-first workflow

PostgreSQL SQL scripts are the Gradivo schema source of truth. EF Core migrations and reverse engineering are not used. Gradivo is not deployed, so `001_initial_schema.sql` is the authoritative clean-install baseline and may be revised when a reviewed contract changes; apply the complete ordered script set to a rebuilt local database before validating the hand-maintained EF Core model.

## Initial schema

Apply `database/schema/001_initial_schema.sql` to an empty PostgreSQL database. The script is transactional and intentionally not idempotent. Apply it first, followed by `002_identity_schema.sql` and `003_learner_identity_fk.sql`, exactly once per clean database.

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

The initial public-table count is `18`. The two Identity scripts add seven tables in the separate `identity` schema. Adjust the connection URL or use PostgreSQL environment variables for local authentication; do not add credentials to repository files.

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

## Hand-maintained EF Core model

`src/Gradivo.Data` contains the manually maintained public-schema `GradivoDbContext`, 18 entity classes, and one Fluent API configuration per table. SQL remains authoritative: after an approved SQL change, update the matching entity and configuration by hand, then validate against a disposable database created from the scripts. No generated entities, T4 templates, or scaffold connection setting remain in the repository.

The maintained model preserves the established base hierarchy: `Language`, `LanguageLevel`, `GrammarTopic`, `VocabularyItem`, `VocabularyTopic`, and `Question` use `PublishableBase`; `GrammarTopicLevel` and `VocabularyItemLevel` use `AuditableBase`; `Learner` uses `ArchivableBase`; all remaining public entities use `Base`. The short-backed domain enums map explicitly to PostgreSQL `SMALLINT`, and JSON payloads remain string-backed `jsonb` columns.

See [`docs/10_ExplicitEfCorePersistenceModel.md`](../docs/10_ExplicitEfCorePersistenceModel.md) for the model-maintenance and integration-test workflow.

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

`learner_vocabulary_item` is part of the initial public schema. It stores a learner's vocabulary self-assessment and practice-priority state, uses restrictive foreign keys to `learner` and `vocabulary_item`, permits only the three short-backed `LearnerVocabularyStatus` values, and prevents duplicate learner/item state through a unique constraint.

Apply the ordered scripts exactly once after `001_initial_schema.sql`:

```bash
psql "$GRADIVO_DATABASE_URL" -v ON_ERROR_STOP=1 -f database/schema/002_identity_schema.sql
psql "$GRADIVO_DATABASE_URL" -v ON_ERROR_STOP=1 -f database/schema/003_learner_identity_fk.sql
```

Identity is deliberately excluded from `GradivoDbContext`. `GradivoIdentityDbContext` is manually maintained in `src/Gradivo.Infrastructure/Identity`; it maps only the separate `identity` schema and must not be merged with the public-schema context. EF Core migrations are not used; the ordered SQL scripts remain the schema authority.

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

The expected identity-table list has seven rows; the public table count is 18 after all ordered scripts are applied. Inspect `pg_indexes` for the `UserNameIndex`, `RoleNameIndex`, `EmailIndex`, and Identity relationship indexes when reviewing the applied schema.

## JSONB strategy

`Question.Configuration`, `AssessmentSessionQuestion.Snapshot`, `QuestionAttempt.Response`, and `VocabularyItem.LexicalData` are hand-maintained `string` properties mapped to PostgreSQL `jsonb`.

`QuestionConfiguration` and `QuestionOption` provide the approved strongly typed representation for the stable question configuration envelope. Partial entity helpers serialize and deserialize that type. Question attempts and vocabulary lexical attributes intentionally use `JsonElement` helpers: both payloads remain extensible until question-processing and language-specific vocabulary requirements are implemented. No polymorphic persistence framework or custom JSONB converter is introduced.

## Assessment persistence baseline

Iteration 10A adds the schema-only contract for authenticated assessment evidence. `assessment_session` is owned by one learner and one language level; `assessment_session_question` stores the immutable server-side snapshot delivered to that session; and `question_attempt` references the assigned question rather than a mutable `question` template. The initial public baseline contains 18 tables.

The complete snapshot and lifecycle contract is documented in [`docs/09_Iteration10A_AssessmentDatabaseContract.md`](../docs/09_Iteration10A_AssessmentDatabaseContract.md). In particular, snapshots may contain correctness metadata and must never be sent intact to learners. The hand-maintained Data model must be reviewed alongside every approved schema change.

For a clean local rebuild, the owner should recreate the disposable database and apply the scripts in this order:

```bash
dropdb gradivo
createdb gradivo
export GRADIVO_DATABASE_URL="postgresql://localhost/gradivo"
psql "$GRADIVO_DATABASE_URL" -v ON_ERROR_STOP=1 -f database/schema/001_initial_schema.sql
psql "$GRADIVO_DATABASE_URL" -v ON_ERROR_STOP=1 -f database/schema/002_identity_schema.sql
psql "$GRADIVO_DATABASE_URL" -v ON_ERROR_STOP=1 -f database/schema/003_learner_identity_fk.sql
```

Only run those commands against an explicitly disposable local database. Apply reviewed curriculum content after the schema scripts, then run the documented build and integration tests. No Identity-schema scaffolding exists or is permitted.

After application, the owner can inspect the contract without changing data:

```sql
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
ORDER BY table_name;

SELECT conname, pg_get_constraintdef(oid)
FROM pg_constraint
WHERE conname IN (
    'chk_assessment_session_status',
    'chk_assessment_session_terminal_timestamps',
    'chk_assessment_session_question_snapshot',
    'uq_assessment_session_question_sequence',
    'uq_question_attempt_assessment_session_question'
)
ORDER BY conname;

SELECT indexname, indexdef
FROM pg_indexes
WHERE schemaname = 'public'
  AND tablename IN ('assessment_session', 'assessment_session_question', 'question_attempt')
ORDER BY tablename, indexname;
```

## Manual runtime verification

After applying the schema and configuring the ignored development connection string, run:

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

The maintained entity classes directly inherit `Base`, `ArchivableBase`, `AuditableBase`, or `PublishableBase`. The abstract base classes are not separate entity types or tables. Every UUID key is explicitly configured with `ValueGeneratedNever()`, preserving application-generated UUID v7 identifiers.
