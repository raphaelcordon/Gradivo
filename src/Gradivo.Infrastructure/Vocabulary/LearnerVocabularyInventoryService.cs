using Gradivo.Application.Identity;
using Gradivo.Application.Vocabulary;
using Gradivo.Data;
using Gradivo.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Infrastructure.Vocabulary;

internal sealed class LearnerVocabularyInventoryService(
    GradivoDbContext dbContext,
    IAuthenticatedLearnerService authenticatedLearnerService) : ILearnerVocabularyInventoryService
{
    public async Task<IReadOnlyList<LearnerVocabularyStateDto>> GetStatesAsync(
        IReadOnlyCollection<Guid> vocabularyItemIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(vocabularyItemIds);

        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        var distinctIds = vocabularyItemIds.Distinct().ToList();

        if (distinctIds.Count == 0)
        {
            return [];
        }

        return await dbContext.LearnerVocabularyItems
            .AsNoTracking()
            .Where(item =>
                item.LearnerId == learner.LearnerId
                && distinctIds.Contains(item.VocabularyItemId))
            .OrderBy(item => item.VocabularyItemId)
            .Select(item => new LearnerVocabularyStateDto(
                item.VocabularyItemId,
                item.SelfAssessmentStatus,
                item.SelfAssessedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<LearnerVocabularyStateDto> SetStateAsync(
        Guid vocabularyItemId,
        LearnerVocabularyStatus status,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status));
        }

        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        var vocabularyItemExists = await dbContext.VocabularyItems.AnyAsync(
            item =>
                item.Id == vocabularyItemId
                && item.IsPublished
                && item.ArchivedAtUtc == null,
            cancellationToken);

        if (!vocabularyItemExists)
        {
            throw new LearnerVocabularyItemNotFoundException();
        }

        var now = DateTimeOffset.UtcNow;
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO learner_vocabulary_item (
                id,
                learner_id,
                vocabulary_item_id,
                self_assessment_status,
                self_assessed_at_utc,
                created_at_utc,
                updated_at_utc)
            VALUES (
                {Guid.CreateVersion7()},
                {learner.LearnerId},
                {vocabularyItemId},
                {(short)status},
                {now},
                {now},
                NULL)
            ON CONFLICT (learner_id, vocabulary_item_id)
            DO UPDATE SET
                self_assessment_status = EXCLUDED.self_assessment_status,
                self_assessed_at_utc = EXCLUDED.self_assessed_at_utc,
                updated_at_utc = EXCLUDED.self_assessed_at_utc;
            """,
            cancellationToken);

        return new LearnerVocabularyStateDto(
            vocabularyItemId,
            status,
            now);
    }
}

public sealed class LearnerVocabularyItemNotFoundException : Exception
{
}
