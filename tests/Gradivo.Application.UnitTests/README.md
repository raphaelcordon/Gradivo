# Application unit tests

This project is intentionally database-free and can run directly from Rider without connection strings or local infrastructure.

The current curriculum read path is a direct EF Core projection with PostgreSQL-specific filtering. Its meaningful behavior depends on the approved relational schema, so no synthetic provider tests or duplicated query-logic tests are included here. Curriculum query behavior is verified only through the opt-in, read-only application startup check documented in `docs/03_CurriculumReadPath.md`.

Add tests here when application-layer logic has observable behavior independent of PostgreSQL, such as validation, transformations, or policy decisions.
