using System.Text.Json;
using Gradivo.Domain.Questions;

namespace Gradivo.Data.Generated.Entities;

public partial class Question
{
    public QuestionConfiguration GetQuestionConfiguration()
    {
        return JsonSerializer.Deserialize<QuestionConfiguration>(Configuration, JsonSerializerOptions.Web)
            ?? throw new InvalidOperationException("Question configuration JSON cannot be null.");
    }

    public void SetQuestionConfiguration(QuestionConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        Configuration = JsonSerializer.Serialize(configuration, JsonSerializerOptions.Web);
    }
}
