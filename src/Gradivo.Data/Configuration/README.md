# Fluent API configuration

`src/Gradivo.Data/Configurations` contains one hand-maintained `IEntityTypeConfiguration<T>` class for each public-schema entity. `GradivoDbContext` discovers them from the Data assembly. Generated entities, partial model hooks, and scaffolding are retired; the PostgreSQL SQL scripts remain authoritative.
