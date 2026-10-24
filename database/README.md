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

After applying every schema change, update `EntityType.t4` for new or renamed tables before scaffolding. The template intentionally fails for an unmapped table so an incomplete inheritance decision cannot silently enter generated code.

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

The script restores the repository-pinned `dotnet-ef` tool and generates only these disposable files:

| Generated output | Namespace |
| --- | --- |
| `src/Gradivo.Data/Generated/GradivoDbContext.cs` | `Gradivo.Data.Generated` |
| `src/Gradivo.Data/Generated/Entities/*.cs` | `Gradivo.Data.Generated.Entities` |

Keep manually maintained EF Core code under `src/Gradivo.Data/Configuration` and entity partial extensions under `src/Gradivo.Data/Extensions`. The scaffold command must never receive a real connection string from a tracked file.

## Base hierarchy

EF Core reverse engineering cannot infer the `Base`, `ArchivableBase`, `AuditableBase`, and `PublishableBase` hierarchy from the relational schema. C# partial declarations also cannot add a base type to a generated class.

The checked-in `src/Gradivo.Data/CodeTemplates/EFCore/EntityType.t4` assigns the base type from the schema dependency graph: `Language`, `LanguageLevel`, `GrammarTopic`, `VocabularyItem`, `VocabularyTopic`, and `Question` use `PublishableBase`; `GrammarTopicLevel` and `VocabularyItemLevel` use `AuditableBase`; `Learner` uses `ArchivableBase`; the remaining entities use `Base`.

The template is a required prerequisite for generated entities. It avoids editing disposable scaffolded classes and keeps subsequent `./database/scaffold.sh` runs repeatable.
