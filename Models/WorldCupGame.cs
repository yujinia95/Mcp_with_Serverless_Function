using System.Text.Json.Serialization;

namespace RemoteMcpFunc.Models;

public class WorldCupGame
{
    [JsonPropertyName("GameId")]
    public int GameId { get; set; }

    [JsonPropertyName("Year")]
    public int Year { get; set; }

    [JsonPropertyName("Gender")]
    public string Gender { get; set; } = string.Empty;

    [JsonPropertyName("City")]
    public string City { get; set; } = string.Empty;

    [JsonPropertyName("Country")]
    public string Country { get; set; } = string.Empty;

    [JsonPropertyName("Continent")]
    public string Continent { get; set; } = string.Empty;

    [JsonPropertyName("Winner")]
    public string Winner { get; set; } = string.Empty;
}