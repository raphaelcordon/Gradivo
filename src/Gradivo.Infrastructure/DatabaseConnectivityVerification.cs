using Gradivo.Data.Generated;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Gradivo.Infrastructure;

public static class DatabaseConnectivityVerification
{
    public static async Task VerifyGradivoDatabaseConnectivityAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GradivoDbContext>();

        if (!await dbContext.Database.CanConnectAsync(cancellationToken))
        {
            throw new InvalidOperationException("Unable to connect to the configured Gradivo PostgreSQL database.");
        }
    }
}
