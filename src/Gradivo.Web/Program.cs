using Gradivo.Web.Components;
using Gradivo.Application;
using Gradivo.Infrastructure;
using Gradivo.Web.Assessment;
using Gradivo.Application.Identity;
using Gradivo.Web.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddGradivoAccountRateLimiting();
builder.Services.AddScoped<GuestAssessmentSession>();
builder.Services.AddScoped<IAuthenticatedUserAccessor, BlazorAuthenticatedUserAccessor>();

var dataProtectionKeyDirectory = builder.Configuration["DataProtection:KeyDirectory"];

if (!string.IsNullOrWhiteSpace(dataProtectionKeyDirectory))
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeyDirectory))
        .SetApplicationName("Gradivo");
}

var app = builder.Build();

if (string.Equals(
        app.Configuration["Database:VerifyConnectivityOnStartup"],
        "true",
        StringComparison.OrdinalIgnoreCase))
{
    await app.Services.VerifyGradivoDatabaseConnectivityAsync();
}

if (string.Equals(
        app.Configuration["Database:VerifyCurriculumReadPathOnStartup"],
        "true",
        StringComparison.OrdinalIgnoreCase))
{
    await app.Services.VerifyCurriculumReadPathAsync();
}

// Configure the HTTP request pipeline.
var forwardedHeadersOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};

// The web container is not published to the host; Nginx is its only externally reachable proxy.
forwardedHeadersOptions.KnownIPNetworks.Clear();
forwardedHeadersOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedHeadersOptions);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapGradivoAccountEndpoints();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
