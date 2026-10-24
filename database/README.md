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

After applying every schema change, set `GRADIVO_SCAFFOLD_CONNECTION` in your shell and run:

```bash
./database/scaffold.sh
```

The script restores the repository-pinned `dotnet-ef` tool and generates only these disposable files:

| Generated output | Namespace |
| --- | --- |
| `src/Gradivo.Data/Generated/GradivoDbContext.cs` | `Gradivo.Data.Generated` |
| `src/Gradivo.Data/Generated/Entities/*.cs` | `Gradivo.Data.Generated.Entities` |

Keep manually maintained EF Core code under `src/Gradivo.Data/Configuration` and entity partial extensions under `src/Gradivo.Data/Extensions`. The scaffold command must never receive a real connection string from a tracked file.

## Base hierarchy

EF Core reverse engineering cannot infer the `Base`, `ArchivableBase`, `AuditableBase`, and `PublishableBase` hierarchy from the relational schema. C# partial declarations also cannot add a base type to a generated class.

Before the first scaffold, add the EF Core T4 reverse-engineering templates to `src/Gradivo.Data/CodeTemplates/EFCore` and commit the customized `EntityType.t4`. That template must assign the base type from the schema dependency graph: `Language`, `LanguageLevel`, `GrammarTopic`, `VocabularyItem`, `VocabularyTopic`, and `Question` use `PublishableBase`; `GrammarTopicLevel` and `VocabularyItemLevel` use `AuditableBase`; `Learner` uses `ArchivableBase`; the remaining entities use `Base`.

This is a required prerequisite for the first generated model. The template avoids editing disposable scaffolded classes and keeps subsequent `./database/scaffold.sh` runs repeatable. The actual template is intentionally deferred until `001_initial_schema.sql` exists, so table and property names can be validated against the source-of-truth schema.
