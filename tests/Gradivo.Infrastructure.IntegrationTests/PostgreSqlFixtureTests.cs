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

        await using var vocabularyCommand = new NpgsqlCommand(
            "SELECT COUNT(*) FROM vocabulary_item;",
            connection);
        var vocabularyItemCount = Convert.ToInt64(
            await vocabularyCommand.ExecuteScalarAsync(TestContext.Current.CancellationToken));

        Assert.Equal(90, vocabularyItemCount);

        await using var verbCommand = new NpgsqlCommand(
            "SELECT COUNT(*) FROM vocabulary_item WHERE part_of_speech = 2;",
            connection);
        var verbCount = Convert.ToInt64(
            await verbCommand.ExecuteScalarAsync(TestContext.Current.CancellationToken));

        Assert.Equal(20, verbCount);
    }
}
