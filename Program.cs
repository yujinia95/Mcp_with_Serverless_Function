using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RemoteMcpFunc.Services;
using RemoteMcpFunc.McpTools;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

// Enable MCP Tool Metadata
builder.EnableMcpToolMetadata();

// Configure MCP Tools with parameters
builder.ConfigureMcpTool(ToolDefinitions.FindGamesInCountryTool.Name)
  .WithProperty(ToolDefinitions.FindGamesInCountryTool.Param.Name, ToolDefinitions.DataTypes.String, ToolDefinitions.FindGamesInCountryTool.Param.Description);

builder.ConfigureMcpTool(ToolDefinitions.FindGamesInCityTool.Name)
  .WithProperty(ToolDefinitions.FindGamesInCityTool.Param.Name, ToolDefinitions.DataTypes.String, ToolDefinitions.FindGamesInCityTool.Param.Description);

builder.ConfigureMcpTool(ToolDefinitions.NumberOfWinsForCountryTool.Name)
  .WithProperty(ToolDefinitions.NumberOfWinsForCountryTool.Param.Name, ToolDefinitions.DataTypes.String, ToolDefinitions.NumberOfWinsForCountryTool.Param.Description);

builder.ConfigureMcpTool(ToolDefinitions.LocationOfNextGamesTool.Name);

builder.ConfigureMcpTool(ToolDefinitions.NumberOfMensGamesPlayedTool.Name);

// Add HttpClient for external API calls
builder.Services.AddHttpClient();

// Register our custom services
builder.Services.AddScoped<WorldCupDataService>();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

builder.Build().Run();
