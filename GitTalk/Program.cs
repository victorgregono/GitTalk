using GitTalk.MCP;
using GitTalk.Services;
using GitTalk.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Se não for modo servidor, executa o McpTester
if (args.Length == 0 || !args.Contains("--server"))
{
    await GitTalk.Tools.McpTester.Main(args);
    return 0;
}

var builder = Host.CreateApplicationBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Register services
builder.Services.AddSingleton<IGitService, GitService>();
builder.Services.AddSingleton<GitMcpServer>();

var host = builder.Build();

// Run MCP Server
var mcpServer = host.Services.GetRequiredService<GitMcpServer>();
var logger = host.Services.GetRequiredService<ILogger<Program>>();

logger.LogInformation("GitTalk MCP Server - Advanced Git Operations");
logger.LogInformation("==========================================");
logger.LogInformation("Server is starting...");

try
{
    using var cts = new CancellationTokenSource();
    Console.CancelKeyPress += (s, e) =>
    {
        logger.LogInformation("Shutdown signal received...");
        e.Cancel = true;
        cts.Cancel();
    };

    await mcpServer.RunAsync(cts.Token);
}
catch (Exception ex)
{
    logger.LogError(ex, "Fatal error occurred");
    return 1;
}

logger.LogInformation("Server stopped gracefully");
return 0;
