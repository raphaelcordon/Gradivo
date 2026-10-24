using Gradivo.Application.Curriculum;
using Gradivo.Data.Generated;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Infrastructure.Curriculum;

internal sealed class CurriculumQueryService(GradivoDbContext dbContext) : ICurriculumQueryService
{
    public async Task<IReadOnlyList<LanguageDto>> GetLanguagesAsync(
        CancellationToken cancellationToken = default) =>
        await dbContext.Languages
            .AsNoTracking()
            .Where(language => language.IsPublished && language.ArchivedAtUtc == null)
            .OrderBy(language => language.SortOrder)
            .ThenBy(language => language.Name)
            .ThenBy(language => language.Code)
            .ThenBy(language => language.Id)
            .Select(language => new LanguageDto(language.Id, language.Code, language.Name))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<LanguageLevelDto>> GetLanguageLevelsAsync(
        Guid languageId,
        CancellationToken cancellationToken = default) =>
        await dbContext.LanguageLevels
            .AsNoTracking()
            .Where(level =>
                level.LanguageId == languageId &&
                level.IsPublished &&
                level.ArchivedAtUtc == null &&
                level.Language.IsPublished &&
                level.Language.ArchivedAtUtc == null)
            .OrderBy(level => level.Sequence)
            .ThenBy(level => level.Code)
            .ThenBy(level => level.Id)
            .Select(level => new LanguageLevelDto(
                level.Id,
                level.Code,
                level.DisplayName,
                level.CefrLevel,
                level.Sequence))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<GrammarTopicDto>> GetGrammarTopicsAsync(
        Guid languageId,
        Guid languageLevelId,
        CancellationToken cancellationToken = default) =>
        await dbContext.GrammarTopicLevels
            .AsNoTracking()
            .Where(assignment =>
                assignment.LanguageLevelId == languageLevelId &&
                assignment.ArchivedAtUtc == null &&
                assignment.LanguageLevel.LanguageId == languageId &&
                assignment.LanguageLevel.IsPublished &&
                assignment.LanguageLevel.ArchivedAtUtc == null &&
                assignment.LanguageLevel.Language.IsPublished &&
                assignment.LanguageLevel.Language.ArchivedAtUtc == null &&
                assignment.GrammarTopic.LanguageId == languageId &&
                assignment.GrammarTopic.IsPublished &&
                assignment.GrammarTopic.ArchivedAtUtc == null)
            .OrderBy(assignment => assignment.GrammarTopic.SortOrder)
            .ThenBy(assignment => assignment.Priority)
            .ThenBy(assignment => assignment.GrammarTopic.Name)
            .ThenBy(assignment => assignment.GrammarTopic.Code)
            .ThenBy(assignment => assignment.GrammarTopic.Id)
            .Select(assignment => new GrammarTopicDto(
                assignment.GrammarTopic.Id,
                assignment.GrammarTopic.ParentTopicId,
                assignment.GrammarTopic.Code,
                assignment.GrammarTopic.Name,
                assignment.GrammarTopic.Description,
                assignment.GrammarTopic.SortOrder,
                assignment.LearningStatus,
                assignment.TargetMastery,
                assignment.Priority))
            .ToListAsync(cancellationToken);
}
