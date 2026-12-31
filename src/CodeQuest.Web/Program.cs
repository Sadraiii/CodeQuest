using System.Text.Json.Serialization;
using CodeQuest.Core.Localization;
using CodeQuest.Infrastructure;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Sandbox;
using CodeQuest.Web;
using CodeQuest.Web.Components;
using CodeQuest.Web.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCodeQuestInfrastructure(
    DatabasePath.Resolve(builder.Configuration.GetConnectionString("CodeQuest"), builder.Environment.ContentRootPath),
    new SeedOptions
    {
        LearnerName = builder.Configuration["CodeQuest:LearnerName"] ?? "Adventurer",
        IncludeDemoProgress = builder.Configuration.GetValue<bool>("CodeQuest:DemoProgress"),
    });

// Learner code runs in separate, limited processes. See CodeQuest.Sandbox.ProcessSandbox.
builder.Services.AddCodeQuestSandbox(options => builder.Configuration.GetSection(SandboxOptions.Section).Bind(options));

builder.Services.AddScoped<CodeQuest.Web.Game.ToastService>();
builder.Services.AddScoped<CodeQuest.Web.Game.PlayerState>();
builder.Services.AddScoped<CodeQuest.Web.Game.IFileSaver, CodeQuest.Web.Game.BrowserFileSaver>();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

await app.MigrateDatabaseAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
else
{
    app.MapOpenApi();
}

// Language: the cookie set by /language/{code}, else the browser's preference, else English.
app.UseRequestLocalization(options =>
{
    var codes = Lang.Supported.Select(l => l.Code).ToArray();
    options.SetDefaultCulture(codes[0]).AddSupportedCultures(codes).AddSupportedUICultures(codes);
    options.ApplyCurrentCultureToResponseHeaders = true;
});

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.UseMonacoEditor();
app.MapStaticAssets();
app.MapCodeQuestApi();
app.MapLanguageSwitch();
app.MapHealthChecks("/health");
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();

/// <summary>Exposed so integration tests can host the app with WebApplicationFactory.</summary>
public partial class Program;
