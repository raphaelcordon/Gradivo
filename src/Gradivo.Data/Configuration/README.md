# Hand-maintained EF Core configuration

Keep all EF Core code that is not reverse-engineered under this directory. `GradivoDbContext.Customizations.cs` implements the generated partial `OnModelCreatingPartial` method and explicitly converts the domain enums to PostgreSQL `SMALLINT` values.

JSONB storage remains configured by the generated mappings as `string` properties. Typed application-facing access is implemented through partial entity extensions in `../Extensions`, not through incompatible property redefinitions.

Do not edit files in `../Generated`. The scaffold command overwrites those files.
