using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace Gradivo.Infrastructure.IntegrationTests;

public sealed class PostgreSqlFixture : IAsyncLifetime
{
    private const string TemplateDatabaseName = "gradivo_test_template";

    private readonly PostgreSqlContainer container;

    public PostgreSqlFixture()
    {
        container = new PostgreSqlBuilder("postgres:16-alpine")
            .WithDatabase(TemplateDatabaseName)
            .WithUsername("gradivo_tests")
            .WithPassword("gradivo_tests")
            .WithResourceMapping(
                GetDatabaseScriptPath("001_schema_initial.sql"),
                "/docker-entrypoint-initdb.d/")
            .WithResourceMapping(
                GetDatabaseScriptPath("002_schema_identity.sql"),
                "/docker-entrypoint-initdb.d/")
            .WithResourceMapping(
                GetDatabaseScriptPath("003_schema_learner_identity_fk.sql"),
                "/docker-entrypoint-initdb.d/")
            .WithResourceMapping(
                GetDatabaseScriptPath("004_schema_learner_vocabulary_inventory.sql"),
                "/docker-entrypoint-initdb.d/")
            .WithResourceMapping(
                GetDatabaseScriptPath("005_content_german_a11_foundation.sql"),
                "/docker-entrypoint-initdb.d/")
            .WithResourceMapping(
                GetDatabaseScriptPath("006_content_german_a11_questions.sql"),
                "/docker-entrypoint-initdb.d/")
            .WithResourceMapping(
                GetDatabaseScriptPath("007_content_german_a11_vocabulary.sql"),
                "/docker-entrypoint-initdb.d/")
            .Build();
    }

    public async ValueTask InitializeAsync()
    {
        await container.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await container.DisposeAsync();
    }

    public async Task<string> CreateDatabaseAsync()
    {
        var databaseName = $"gradivo_test_{Guid.NewGuid():N}";

        await using var connection = new NpgsqlConnection(BuildConnectionString("postgres"));
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(
            $"CREATE DATABASE {databaseName} TEMPLATE {TemplateDatabaseName};",
            connection);
        await command.ExecuteNonQueryAsync();

        return BuildConnectionString(databaseName);
    }

    private string BuildConnectionString(string databaseName)
    {
        var builder = new NpgsqlConnectionStringBuilder(container.GetConnectionString())
        {
            Database = databaseName
        };

        return builder.ConnectionString;
    }

    private static string GetDatabaseScriptPath(string fileName)
    {
        return Path.Combine(AppContext.BaseDirectory, "DatabaseScripts", fileName);
    }
}

[CollectionDefinition(Name)]
public sealed class PostgreSqlCollection : ICollectionFixture<PostgreSqlFixture>
{
    public const string Name = "PostgreSQL integration";
}
