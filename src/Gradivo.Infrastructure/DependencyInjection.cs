using Gradivo.Application.Curriculum;
using Gradivo.Application.Assessments;
using Gradivo.Application.Identity;
using Gradivo.Application.LearningPath;
using Gradivo.Application.Vocabulary;
using Gradivo.Data;
using Gradivo.Infrastructure.Assessments;
using Gradivo.Infrastructure.Identity;
using Gradivo.Infrastructure.LearningPath;
using Gradivo.Infrastructure.Curriculum;
using Gradivo.Infrastructure.Vocabulary;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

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
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequiredUniqueChars = 4;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddSignInManager()
            .AddEntityFrameworkStores<GradivoIdentityDbContext>()
            .AddDefaultTokenProviders();
        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();
        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "Gradivo.Identity";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.ExpireTimeSpan = TimeSpan.FromDays(14);
            options.SlidingExpiration = true;
        });
        services.Configure<SecurityStampValidatorOptions>(options =>
            options.ValidationInterval = TimeSpan.FromMinutes(30));
        services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromHours(24));
        services.AddAuthorization(options => options.AddPolicy(
            GradivoAuthorizationPolicies.ConfirmedAccount,
            policy => policy
                .RequireAuthenticatedUser()
                .AddRequirements(new ConfirmedEmailRequirement())));
        services.AddScoped<IAuthorizationHandler, ConfirmedEmailHandler>();
        services.AddScoped<ICurriculumQueryService, CurriculumQueryService>();
        services.AddScoped<ILearningPathQueryService, LearningPathQueryService>();
        services.AddScoped<IAssessmentQuestionService, AssessmentQuestionService>();
        services.AddScoped<IPersistentAssessmentService, PersistentAssessmentService>();
        services.AddScoped<ILearnerVocabularyInventoryService, LearnerVocabularyInventoryService>();
        services.AddScoped<IVocabularyCatalogueService, VocabularyCatalogueService>();
        services.AddScoped<IAuthenticatedLearnerService, AuthenticatedLearnerService>();
        services.Configure<EmailDeliveryOptions>(configuration.GetSection(EmailDeliveryOptions.SectionName));
        services.AddOptions<PostmarkSettings>()
            .Bind(configuration.GetSection(PostmarkSettings.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.ApiToken), "PostmarkSettings:ApiToken is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.SenderEmail), "PostmarkSettings:SenderEmail is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.SenderName), "PostmarkSettings:SenderName is required.")
            .ValidateOnStart();
        services.AddOptions<PostmarkTemplateOptions>()
            .Bind(configuration.GetSection(PostmarkTemplateOptions.SectionName));
        services.AddHttpClient<PostmarkAccountEmailSender>(client =>
        {
            client.BaseAddress = new Uri("https://api.postmarkapp.com/");
        });
        services.AddTransient<IAccountEmailSender>(serviceProvider =>
            serviceProvider.GetRequiredService<PostmarkAccountEmailSender>());

        return services;
    }
}
