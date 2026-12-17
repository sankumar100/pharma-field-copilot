using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

// MCP server "rx-insights". Real tools arrive in Weeks 3-4; for now one ping tool proves it runs.
var builder = Host.CreateApplicationBuilder(args);
// stdout carries MCP messages, so send all logs to stderr.
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();
await builder.Build().RunAsync();

[McpServerToolType]
public static class HealthTools
{
    [McpServerTool, Description("Checks that the rx-insights server is running.")]
    public static string Ping() => "rx-insights: ok";
}
