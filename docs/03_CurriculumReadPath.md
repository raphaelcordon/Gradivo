# Curriculum read path

`ICurriculumQueryService` is the application-facing, read-only contract for the curriculum catalogue. Its DTOs are defined in `Gradivo.Application`, so EF Core entities in `Gradivo.Data.Generated` do not cross the persistence boundary.

The infrastructure implementation uses one `GradivoDbContext` query per operation, `AsNoTracking()`, direct DTO projections, and the caller's cancellation token. `AddInfrastructure()` registers the implementation as scoped with the existing scoped DbContext.

## Query rules

`GetLanguagesAsync` returns languages where `is_published` is true and `archived_at_utc` is null. It orders by `sort_order`, `name`, `code`, then `id`.

`GetLanguageLevelsAsync(languageId)` applies the same publication and archive requirements to both the level and its language. It orders by `sequence`, `code`, then `id`. `CefrLevel` is returned independently of the curriculum-level `Code`, preserving distinctions such as `A1.1` and `A1.2`.

`GetGrammarTopicsAsync(languageId, languageLevelId)` starts from `grammar_topic_level`. It requires an active assignment, a published/non-archived selected level whose language matches `languageId`, and a published/non-archived topic whose language also matches `languageId`. It orders topics by topic `sort_order`, assignment `priority`, topic `name`, topic `code`, then topic `id`. The result includes the assignment's `LearningStatus`, `TargetMastery`, and `Priority` for later learning workflows.

All collection operations return an empty list for an unknown, unpublished, archived, or cross-language parent identifier. This is deliberately the same result as a valid parent that has no qualifying children; the read contract does not expose persistence errors or distinguish those cases.

## Unit tests

`tests/Gradivo.Application.UnitTests` is a database-free xUnit project. It has no connection-string configuration, no database provider, and no test fixture that creates or modifies persistent records. It can run directly from Rider.

The current curriculum read path has no database-independent behavior worth testing: it is a direct EF Core projection whose filtering, relationship joins, and ordering must be evaluated by PostgreSQL against the approved schema. The unit-test project intentionally contains no fabricated provider tests or tests that duplicate LINQ expressions. Add tests there when application-layer validation, transformation, or policy behavior is introduced.

## Read-only database verification

Database verification is separate from unit tests and is disabled by default. With the existing configured `ConnectionStrings:GradivoDatabase`, set `Database__VerifyCurriculumReadPathOnStartup` for an explicit application startup check:

```bash
Database__VerifyCurriculumReadPathOnStartup=true dotnet run --project src/Gradivo.Web
```

The check resolves `ICurriculumQueryService` through dependency injection and executes `GetLanguagesAsync`, `GetLanguageLevelsAsync`, and `GetGrammarTopicsAsync`. It never creates a database or schema and never inserts, updates, or deletes data. It safely accepts an empty catalogue by using `Guid.Empty` for dependent collection queries when no published language or level exists.

This confirms service resolution, EF Core model initialization, Npgsql query execution, and basic read permissions. It does not provide comprehensive behavioral coverage for all PostgreSQL filtering and ordering cases; that coverage is intentionally deferred until an approved database-verification workflow exists.
