using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace ConsoleApp1;

class Program
{
    private static string _connectionString;
    static void Main(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appconfig.json")
            .Build();
        _connectionString = config.GetConnectionString("DefaultConnection");

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        //1
        ShowAllSessions(connection);

        //2
        ShowTopGames(connection);

        //3
        ShowMembersRating(connection);

    }
    public static void ShowAllSessions(SqlConnection connection)
    {
    Console.WriteLine("\n=== ALL SESSIONS ===");

    var selectAllSessions = @"
        SELECT g.Title, m.FullName, s.Date, s.DurationMinutes
        FROM Sessions s
        JOIN Games g ON s.GameId = g.Id
        JOIN Members m ON s.MemberId = m.Id
    ;";

    var sessions = connection.Query(selectAllSessions);

    foreach (var s in sessions)
        Console.WriteLine($"{s.Title} | {s.FullName} | {s.Date} | {s.DurationMinutes} min");
    }

    public static void ShowTopGames(SqlConnection connection)
    {
    Console.WriteLine("\n=== TOP 3 GAMES ===");

    var selectTopGames = @"
        SELECT TOP 3 g.Title,
               SUM(s.DurationMinutes) / 60.0 AS Hours
        FROM Sessions s
        JOIN Games g ON s.GameId = g.Id
        GROUP BY g.Title
        ORDER BY Hours DESC
    ;";

    var games = connection.Query(selectTopGames);

    foreach (var g in games)
        Console.WriteLine($"{g.Title} - {g.Hours} hours");
    }

    public static void ShowMembersRating(SqlConnection connection)
    {
        Console.WriteLine("\n=== MEMBERS RATING===");

        string SelectMemberRating = @"
        SELECT m.FullName,
               SUM(s.DurationMinutes) AS TotalMinutes
        FROM Sessions s
        JOIN Members m ON s.MemberId = m.Id
        GROUP BY m.FullName
        ORDER BY TotalMinutes DESC
    ;";

    var members = connection.Query(SelectMemberRating);

    foreach (var m in members)
        Console.WriteLine($"{m.FullName} - {m.TotalMinutes} minutes");
    }
}

