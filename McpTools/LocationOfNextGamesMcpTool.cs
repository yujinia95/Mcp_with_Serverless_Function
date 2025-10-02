using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using RemoteMcpFunc.Services;

namespace RemoteMcpFunc.McpTools;

public class LocationOfNextGamesMcpTool
{
    private readonly WorldCupDataService _dataService;

    public LocationOfNextGamesMcpTool(WorldCupDataService dataService)
    {
        _dataService = dataService;
    }

    [Function("LocationOfNextGames")]
    public async Task<IActionResult> Run(
        [McpToolTrigger(ToolDefinitions.LocationOfNextGamesTool.Name, ToolDefinitions.LocationOfNextGamesTool.Description)]
        ToolInvocationContext context
    )
    {
        try
        {
            var location = await _dataService.GetNextGamesLocationAsync();
            return new OkObjectResult($"The next games will be held in: {location}");
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"Error retrieving next games location: {ex.Message}");
        }
    }
}
