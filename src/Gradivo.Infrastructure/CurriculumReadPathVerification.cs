using Gradivo.Application.Curriculum;
using Microsoft.Extensions.DependencyInjection;

namespace Gradivo.Infrastructure;

public static class CurriculumReadPathVerification
{
    public static async Task VerifyCurriculumReadPathAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var curriculumQueryService = scope.ServiceProvider.GetRequiredService<ICurriculumQueryService>();

        var languages = await curriculumQueryService.GetLanguagesAsync(cancellationToken);
        var languageId = languages.FirstOrDefault()?.Id ?? Guid.Empty;
        var levels = await curriculumQueryService.GetLanguageLevelsAsync(languageId, cancellationToken);
        var languageLevelId = levels.FirstOrDefault()?.Id ?? Guid.Empty;

        await curriculumQueryService.GetGrammarTopicsAsync(languageId, languageLevelId, cancellationToken);
    }
}
