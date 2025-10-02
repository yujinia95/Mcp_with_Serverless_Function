using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using RemoteMcpFunc.Services;

namespace RemoteMcpFunc.McpTools;

public class NumberOfWinsForCountryMcpTool
{
    private readonly WorldCupDataService _dataService;

    public NumberOfWinsForCountryMcpTool(WorldCupDataService dataService)
    {
        _dataService = dataService;
    }

    [Function("NumberOfWinsForCountryTool")]
    public async Task<IActionResult> Run(
        [McpToolTrigger(ToolDefinitions.NumberOfWinsForCountryTool.Name, ToolDefinitions.NumberOfWinsForCountryTool.Description)]
        ToolInvocationContext context,
        [McpToolProperty(ToolDefinitions.NumberOfWinsForCountryTool.Param.Name, ToolDefinitions.DataTypes.String, ToolDefinitions.NumberOfWinsForCountryTool.Param.Description)]
        string country
    )
    {
        try
        {
            if (string.IsNullOrWhiteSpace(country))
            {
                return new BadRequestObjectResult("Country parameter is required.");
            }

            var wins = await _dataService.GetCountryWorldCupWinsAsync(country);
            return new OkObjectResult($"{country} has won the men's soccer World Cup {wins} times.");
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"Error retrieving {country}'s World Cup wins: {ex.Message}");
        }
    }
}
