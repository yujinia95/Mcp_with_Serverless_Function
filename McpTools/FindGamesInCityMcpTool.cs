using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using RemoteMcpFunc.Services;
using System.Text.Json;

namespace RemoteMcpFunc.McpTools;

public class FindGamesInCityMcpTool
{
    private readonly WorldCupDataService _dataService;

    public FindGamesInCityMcpTool(WorldCupDataService dataService)
    {
        _dataService = dataService;
    }

    [Function("FindGamesInCityTool")]
    public async Task<IActionResult> Run(
        [McpToolTrigger(ToolDefinitions.FindGamesInCityTool.Name, ToolDefinitions.FindGamesInCityTool.Description)]
        ToolInvocationContext context,
        [McpToolProperty(ToolDefinitions.FindGamesInCityTool.Param.Name, ToolDefinitions.DataTypes.String, ToolDefinitions.FindGamesInCityTool.Param.Description)]
        string city
    )
    {
        try
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return new BadRequestObjectResult("City parameter is required.");
            }

            var games = await _dataService.GetGamesInCityAsync(city);
            var result = games.Select(g => new
            {
                GameId = g.GameId,
                Year = g.Year,
                Gender = g.Gender,
                City = g.City,
                Country = g.Country,
                Winner = g.Winner
            }).ToList();

            if (!result.Any())
            {
                return new OkObjectResult($"No games found played in {city}.");
            }

            var jsonResult = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            return new OkObjectResult($"Games played in {city}:\n{jsonResult}");
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"Error retrieving games in {city}: {ex.Message}");
        }
    }
}
