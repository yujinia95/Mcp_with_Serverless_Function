using System;

namespace RemoteMcpFunc.McpTools;

public class ToolDefinitions
{
    public static class FindGamesInCountryTool
    {
        public const string Name = "FindGamesInCountryTool";
        public const string Description = "Finds all games played in a specific country";

        public static class Param
        {
            public const string Name = "country";
            public const string Description = "The country name to search for games";
        }
    }

    public static class FindGamesInCityTool
    {
        public const string Name = "FindGamesInCityTool";
        public const string Description = "Finds all games played in a specific city";

        public static class Param
        {
            public const string Name = "city";
            public const string Description = "The city name to search for games";
        }
    }

    public static class NumberOfWinsForCountryTool
    {
        public const string Name = "NumberOfWinsForCountryTool";
        public const string Description = "Finds the number of times a specific country has won the World Cup";

        public static class Param
        {
            public const string Name = "country";
            public const string Description = "The country name to count World Cup wins for";
        }
    }

    public static class LocationOfNextGamesTool
    {
        public const string Name = "LocationOfNextGames";
        public const string Description = "Finds the location of the next games.";

        public static class Param
        {
            public const string Name = "Location";
            public const string Description = "The location of the next games.";
        }
    }

    public static class NumberOfMensGamesPlayedTool
    {
        public const string Name = "NumberOfMensGamesPlayed";
        public const string Description = "Finds the number of men's games played.";

        public static class Param
        {
            public const string Name = "MensGamesPlayed";
            public const string Description = "The number of men's games played.";
        }
    }

    public static class DataTypes
    {
        public const string Number = "number";
        public const string String = "string";
    }
}
