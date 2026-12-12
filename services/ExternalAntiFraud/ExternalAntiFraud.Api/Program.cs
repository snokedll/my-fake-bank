using ExternalAntiFraud.Api.Docs;
using ExternalAntiFraud.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<RiskStore>();
builder.Services.AddSingleton<DecisionEngine>();
builder.Services.AddSingleton<RiskProcessor>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<RiskProcessor>());
builder.Services.AddHttpClient();

var app = builder.Build();

app.MapControllers();
app.MapGet("/docs", () => Results.Content(DocsPage.Html, "text/html; charset=utf-8"));

app.Run();
