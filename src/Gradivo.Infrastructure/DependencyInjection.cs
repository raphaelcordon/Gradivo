using Gradivo.Application.Curriculum;
using Gradivo.Application.Assessments;
using Gradivo.Data.Generated;
using Gradivo.Infrastructure.Assessments;
using Gradivo.Infrastructure.Identity;
using Gradivo.Infrastructure.Curriculum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Gradivo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString("GradivoDatabase");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "The 'ConnectionStrings:GradivoDatabase' configuration value is required.");
        }

        services.AddDbContext<GradivoDbContext>(options => options.UseNpgsql(connectionString));
        services.AddDbContext<GradivoIdentityDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<ICurriculumQueryService, CurriculumQueryService>();
        services.AddScoped<IAssessmentQuestionService, AssessmentQuestionService>();

        return services;
    }
}
