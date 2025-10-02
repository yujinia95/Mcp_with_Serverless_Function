using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using RemoteMcpFunc.Services;
using System.Text.Json;

namespace RemoteMcpFunc.McpTools;

public class FindGamesInCountryMcpTool
{
    private readonly WorldCupDataService _dataService;

    public FindGamesInCountryMcpTool(WorldCupDataService dataService)
    {
        _dataService = dataService;
    }

    [Function("FindGamesInCountryTool")]
    public async Task<IActionResult> Run(
        [McpToolTrigger(ToolDefinitions.FindGamesInCountryTool.Name, ToolDefinitions.FindGamesInCountryTool.Description)]
        ToolInvocationContext context,
        [McpToolProperty(ToolDefinitions.FindGamesInCountryTool.Param.Name, ToolDefinitions.DataTypes.String, ToolDefinitions.FindGamesInCountryTool.Param.Description)]
        string country
    )
    {
        try
        {
            if (string.IsNullOrWhiteSpace(country))
            {
                return new BadRequestObjectResult("Country parameter is required.");
            }

            var games = await _dataService.GetGamesInCountryAsync(country);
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
                return new OkObjectResult($"No games found played in {country}.");
            }

            var jsonResult = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            return new OkObjectResult($"Games played in {country}:\n{jsonResult}");
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"Error retrieving games in {country}: {ex.Message}");
        }
    }
}
