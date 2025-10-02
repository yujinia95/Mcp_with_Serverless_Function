using RemoteMcpFunc.Models;
using System.Text.Json;

namespace RemoteMcpFunc.Services;

public class WorldCupDataService
{
    private readonly HttpClient _httpClient;
    private const string DataUrl = "https://gist.githubusercontent.com/medhatelmasry/bc40ebfa5ed41b7512e36e6bfbcd18bd/raw/f24b734bb012061e97fead5980c34ffa0d73587e/fifa-world-cup.json";
    private List<WorldCupGame>? _cachedGames;

    public WorldCupDataService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<WorldCupGame>> GetAllGamesAsync()
    {
        if (_cachedGames != null)
        {
            return _cachedGames;
        }

        try
        {
            var response = await _httpClient.GetStringAsync(DataUrl);
            _cachedGames = JsonSerializer.Deserialize<List<WorldCupGame>>(response) ?? new List<WorldCupGame>();
            return _cachedGames;
        }
        catch (Exception ex)
        {
            // Log error and return empty list
            Console.WriteLine($"Error fetching World Cup data: {ex.Message}");
            return new List<WorldCupGame>();
        }
    }

    public async Task<IEnumerable<WorldCupGame>> GetGamesInCountryAsync(string country)
    {
        var games = await GetAllGamesAsync();
        return games.Where(g => g.Country.Contains(country, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<WorldCupGame>> GetGamesInCityAsync(string city)
    {
        var games = await GetAllGamesAsync();
        return games.Where(g => g.City.Contains(city, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<int> GetBrazilMensWorldCupWinsAsync()
    {
        var games = await GetAllGamesAsync();
        return games.Count(g => 
            g.Gender.Equals("Men", StringComparison.OrdinalIgnoreCase) &&
            g.Winner.Equals("Brazil", StringComparison.OrdinalIgnoreCase));
    }

    public async Task<int> GetCountryWorldCupWinsAsync(string country)
    {
        var games = await GetAllGamesAsync();
        return games.Count(g => 
            g.Gender.Equals("Men", StringComparison.OrdinalIgnoreCase) &&
            g.Winner.Equals(country, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<string> GetNextGamesLocationAsync()
    {
        var games = await GetAllGamesAsync();
        var currentYear = DateTime.Now.Year;
        var futureGames = games.Where(g => g.Year > currentYear).OrderBy(g => g.Year);
        
        if (futureGames.Any())
        {
            var nextGame = futureGames.First();
            return $"{nextGame.City}, {nextGame.Country} (Year: {nextGame.Year})";
        }
        
        return "No future games scheduled in the dataset";
    }

    public async Task<int> GetNumberOfMensGamesPlayedAsync()
    {
        var games = await GetAllGamesAsync();
        return games.Count(g => g.Gender.Equals("Men", StringComparison.OrdinalIgnoreCase));
    }
}