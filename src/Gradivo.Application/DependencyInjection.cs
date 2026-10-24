using Microsoft.Extensions.DependencyInjection;
using Gradivo.Application.Questions;

namespace Gradivo.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IQuestionEvaluator, QuestionEvaluator>();

        return services;
    }
}
