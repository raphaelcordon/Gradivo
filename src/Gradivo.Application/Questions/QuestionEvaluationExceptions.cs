using Gradivo.Domain.Enums;

namespace Gradivo.Application.Questions;

public sealed class InvalidQuestionConfigurationException(string message)
    : ArgumentException(message);

public sealed class InvalidQuestionResponseException(string message)
    : ArgumentException(message);

public sealed class UnsupportedQuestionTypeException(QuestionType questionType)
    : NotSupportedException($"Question type '{questionType}' is not supported for evaluation.");
