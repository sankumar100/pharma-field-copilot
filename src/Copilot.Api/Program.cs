using Copilot.Agent;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<CopilotAgent>();
var app = builder.Build();

app.MapGet("/health", (CopilotAgent agent) => Results.Ok(new { status = "ok", agent = agent.Name }));

app.Run();
