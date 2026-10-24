using Gradivo.Domain.Enums;
using Gradivo.Domain.Questions;

namespace Gradivo.Application.Questions;

public interface IQuestionEvaluator
{
    QuestionEvaluationResult Evaluate(
        QuestionType questionType,
        QuestionConfiguration configuration,
        QuestionResponse response);
}
