using Gradivo.Application.Identity;
using Gradivo.Application.Vocabulary;
using Gradivo.Data;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Infrastructure.Vocabulary;

internal sealed class VocabularyCatalogueService(
    GradivoDbContext dbContext,
    IAuthenticatedLearnerService authenticatedLearnerService) : IVocabularyCatalogueService
{
    public async Task<VocabularyCatalogueDto?> GetForLevelAsync(
        Guid languageLevelId,
        CancellationToken cancellationToken = default)
    {
        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        var level = await dbContext.LanguageLevels
            .AsNoTracking()
            .Where(level =>
                level.Id == languageLevelId
                && level.IsPublished
                && level.ArchivedAtUtc == null
                && level.Language.IsPublished
                && level.Language.ArchivedAtUtc == null)
            .Select(level => new
            {
                level.Id,
                LanguageCode = level.Language.Code,
                LevelCode = level.Code
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (level is null)
        {
            return null;
        }

        var items = await dbContext.VocabularyItems
            .AsNoTracking()
            .Where(item =>
                item.IsPublished
                && item.ArchivedAtUtc == null
                && item.VocabularyItemLevels.Any(assignment =>
                    assignment.LanguageLevelId == level.Id
                    && assignment.ArchivedAtUtc == null))
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Lemma)
            .Select(item => new
            {
                item.Id,
                item.Lemma,
                item.PartOfSpeech,
                item.Translation,
                Topics = item.VocabularyItemTopics
                    .Where(assignment =>
                        assignment.VocabularyTopic.IsPublished
                        && assignment.VocabularyTopic.ArchivedAtUtc == null)
                    .OrderBy(assignment => assignment.VocabularyTopic.SortOrder)
                    .Select(assignment => assignment.VocabularyTopic.Name)
                    .ToList(),
                PersonalState = dbContext.LearnerVocabularyItems
                    .Where(state =>
                        state.LearnerId == learner.LearnerId
                        && state.VocabularyItemId == item.Id)
                    .Select(state => new
                    {
                        state.SelfAssessmentStatus,
                        state.SelfAssessedAtUtc,
                        state.IsPracticePriority
                    })
                    .SingleOrDefault()
            })
            .ToListAsync(cancellationToken);

        return new VocabularyCatalogueDto(
            level.Id,
            level.LanguageCode,
            level.LevelCode,
            items.Select(item => new VocabularyCatalogueItemDto(
                    item.Id,
                    item.Lemma,
                    item.PartOfSpeech,
                    item.Translation,
                    item.Topics,
                    item.PersonalState?.SelfAssessmentStatus,
                    item.PersonalState?.SelfAssessedAtUtc,
                    item.PersonalState?.IsPracticePriority ?? false))
                .ToList());
    }
}
