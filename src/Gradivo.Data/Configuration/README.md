# Hand-maintained EF Core configuration

Keep all EF Core code that is not reverse-engineered under this directory. After the initial scaffold, `GradivoDbContext.Customizations.cs` should implement the generated partial `OnModelCreatingPartial` method here. JSONB mappings, enum conversions, and model conventions belong there.

Do not edit files in `../Generated`. The scaffold command overwrites those files.
