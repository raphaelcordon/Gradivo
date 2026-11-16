using Npgsql;
using Xunit;

namespace Gradivo.Infrastructure.IntegrationTests;

[Collection(PostgreSqlCollection.Name)]
public sealed class PostgreSqlFixtureTests(PostgreSqlFixture fixture)
{
    [Fact]
    public async Task CreateDatabaseAsync_creates_an_isolated_database_with_the_authoritative_schema()
    {
        var connectionString = await fixture.CreateDatabaseAsync();

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);

        await using var command = new NpgsqlCommand(
            """
            SELECT COUNT(*)
            FROM information_schema.tables
            WHERE table_schema = 'public';
            """,
            connection);
        var publicTableCount = Convert.ToInt64(
            await command.ExecuteScalarAsync(TestContext.Current.CancellationToken));

        Assert.Equal(18, publicTableCount);
    }
}
