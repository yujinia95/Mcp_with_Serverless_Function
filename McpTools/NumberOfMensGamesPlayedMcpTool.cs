using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using RemoteMcpFunc.Services;

namespace RemoteMcpFunc.McpTools;

public class NumberOfMensGamesPlayedMcpTool
{
    private readonly WorldCupDataService _dataService;

    public NumberOfMensGamesPlayedMcpTool(WorldCupDataService dataService)
    {
        _dataService = dataService;
    }

    [Function("NumberOfMensGamesPlayed")]
    public async Task<IActionResult> Run(
        [McpToolTrigger(ToolDefinitions.NumberOfMensGamesPlayedTool.Name, ToolDefinitions.NumberOfMensGamesPlayedTool.Description)]
        ToolInvocationContext context
    )
    {
        try
        {
            var count = await _dataService.GetNumberOfMensGamesPlayedAsync();
            return new OkObjectResult($"Total number of men's World Cup games played: {count}");
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"Error retrieving number of men's games: {ex.Message}");
        }
    }
}
