using Gradivo.Application.Assessments;
using Gradivo.Application.Questions;
using Gradivo.Data;
using Gradivo.Domain.Enums;
using Gradivo.Domain.Questions;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Infrastructure.Assessments;

internal sealed class AssessmentQuestionService(
    GradivoDbContext dbContext,
    IQuestionEvaluator evaluator) : IAssessmentQuestionService
{
    public async Task<IReadOnlyList<AssessmentQuestionDto>> GetGermanA11QuestionsAsync(
        CancellationToken cancellationToken = default)
    {
        var questions = await dbContext.Questions
            .AsNoTracking()
            .Where(question =>
                question.IsPublished &&
                question.ArchivedAtUtc == null &&
                question.Language.IsPublished &&
                question.Language.ArchivedAtUtc == null &&
                question.Language.Code == "de" &&
                question.QuestionLevels.Any(level =>
                    level.LanguageLevel.IsPublished &&
                    level.LanguageLevel.ArchivedAtUtc == null &&
                    level.LanguageLevel.LanguageId == question.LanguageId &&
                    level.LanguageLevel.Code == "A1.1"))
            .OrderBy(question => question.SortOrder)
            .ThenBy(question => question.Id)
            .Select(question => new
            {
                question.Id,
                question.QuestionType,
                question.Prompt,
                question.Explanation,
                question.Configuration,
                GrammarTopic = question.QuestionGrammarTopics
                    .Where(assignment =>
                        assignment.GrammarTopic.IsPublished &&
                        assignment.GrammarTopic.ArchivedAtUtc == null)
                    .OrderBy(assignment => assignment.GrammarTopic.SortOrder)
                    .Select(assignment => assignment.GrammarTopic.Name)
                    .FirstOrDefault(),
                VocabularyItem = question.QuestionVocabularyItems
                    .Where(assignment =>
                        assignment.VocabularyItem.IsPublished &&
                        assignment.VocabularyItem.ArchivedAtUtc == null)
                    .OrderByDescending(assignment => assignment.Weight)
                    .ThenBy(assignment => assignment.VocabularyItem.Lemma)
                    .Select(assignment => new AssessmentVocabularyItemDto(
                        assignment.VocabularyItemId,
                        assignment.VocabularyItem.Lemma,
                        assignment.VocabularyItem.Translation))
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return questions.Select(question => ToLearnerDto(
                question.Id,
                question.QuestionType,
                question.Prompt,
                question.Explanation,
                question.GrammarTopic,
                question.Configuration,
                question.VocabularyItem))
            .ToList();
    }

    public async Task<AssessmentAnswerResult> EvaluateAsync(
        Guid questionId,
        QuestionResponse response,
        CancellationToken cancellationToken = default)
    {
        var question = await dbContext.Questions
            .AsNoTracking()
            .SingleOrDefaultAsync(question =>
                question.Id == questionId &&
                question.IsPublished &&
                question.ArchivedAtUtc == null &&
                question.Language.IsPublished &&
                question.Language.ArchivedAtUtc == null &&
                question.Language.Code == "de" &&
                question.QuestionLevels.Any(level =>
                    level.LanguageLevel.IsPublished &&
                    level.LanguageLevel.ArchivedAtUtc == null &&
                    level.LanguageLevel.LanguageId == question.LanguageId &&
                    level.LanguageLevel.Code == "A1.1"), cancellationToken);

        if (question is null)
        {
            throw new InvalidOperationException("The requested assessment question is unavailable.");
        }

        var result = evaluator.Evaluate(
            question.QuestionType,
            question.GetQuestionConfiguration(),
            response);

        return new AssessmentAnswerResult(result.IsCorrect);
    }

    private static AssessmentQuestionDto ToLearnerDto(
        Guid id,
        QuestionType questionType,
        string prompt,
        string? explanation,
        string? grammarTopic,
        string configurationJson,
        AssessmentVocabularyItemDto? vocabularyItem)
    {
        var configuration = System.Text.Json.JsonSerializer.Deserialize<QuestionConfiguration>(
            configurationJson,
            System.Text.Json.JsonSerializerOptions.Web)
            ?? throw new InvalidOperationException("Question configuration JSON cannot be null.");

        return questionType switch
        {
            QuestionType.MultipleChoice => new AssessmentQuestionDto(
                id,
                QuestionKind.MultipleChoice,
                prompt,
                explanation,
                grammarTopic,
                configuration.Options?
                    .Select(option => new AssessmentQuestionOptionDto(option.Id, option.Text))
                    .ToList() ?? [],
                vocabularyItem),
            QuestionType.FillBlank => new AssessmentQuestionDto(
                id,
                QuestionKind.FillBlank,
                prompt,
                explanation,
                grammarTopic,
                [],
                vocabularyItem),
            _ => throw new NotSupportedException("This assessment contains an unsupported question type.")
        };
    }
}
