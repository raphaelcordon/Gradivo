# Explicit EF Core persistence model

Gradivo remains PostgreSQL database-first: the ordered SQL scripts are the schema authority, and EF Core migrations, `EnsureCreated`, and reverse engineering are not used. The former scaffold workflow was retired because a context generated against an incomplete database could silently remove the application's public `DbSet` surface.

`Gradivo.Data` now owns a hand-maintained `GradivoDbContext`, 17 entities in `Entities`, and one `IEntityTypeConfiguration<T>` per public table in `Configurations`. Configurations explicitly map PostgreSQL table and column names, keys, foreign keys, indexes, short-backed enums, `TIMESTAMPTZ`, `NUMERIC(5,4)`, and `jsonb` fields. Identity remains isolated in `Gradivo.Infrastructure.Identity.GradivoIdentityDbContext` and continues to own only the `identity` schema.

## Change workflow

1. Review and change the authoritative SQL baseline or an approved future schema script.
2. Rebuild only a disposable local database when appropriate.
3. Update the matching Data entity and its Fluent configuration.
4. Update affected services and focused tests.
5. Run the database integration tests against an explicitly configured disposable PostgreSQL database.

Never generate migrations or scaffold source as part of this workflow. JSONB payloads remain string-backed: question configuration, vocabulary lexical data, assigned-question snapshots, and submitted responses are serialized by the existing application contracts rather than custom polymorphic EF converters.

The integration test project contains model-metadata coverage for all 17 public entities and the critical enum, JSONB, and assigned-question attempt mappings. Owner-run database integration coverage must use an explicitly disposable database populated by the SQL scripts; it must not default to a developer's ordinary Gradivo database.
