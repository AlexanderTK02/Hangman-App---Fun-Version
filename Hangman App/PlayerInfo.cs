using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman_App;
internal class PlayerInfo
{
    public string? Name { get; set; }
    public int TotalGuesses { get; set; }

    public int Score { get; set; }

    private const string HighscoreFile = "Highscores.txt";

    public PlayerInfo(string name)
    {
        Name = name;
        TotalGuesses = 0;

        Score = 0;
    }

    public void AddScore(int points)
    {
        Score += points;
    }

    public static void SaveHighScore(PlayerInfo player)
    {
        var highscores = LoadHighscores();
        highscores.Add(player);

        var topScores = highscores
            .OrderByDescending(player => player.Score)
            .Take(10)
            .ToList();

        File.WriteAllLines(HighscoreFile, topScores.Select(player => $"{player.Name}, {player.Score}"));
    }

    public static List<PlayerInfo> LoadHighscores()
    {
        var highscores = new List<PlayerInfo>();
        if (!File.Exists(HighscoreFile))
            return highscores;

        var lines = File.ReadAllLines(HighscoreFile);
        foreach (var line in lines)
        {
            var parts = line.Split(',');
            if (parts.Length == 2 && int.TryParse(parts[1], out int score))
            {
                highscores.Add(new PlayerInfo(parts[0]) {  Score = score });
            }
        }
        return highscores;
    }

    public static void ShowHighscores()
    {
        var highscores = LoadHighscores();

        Console.WriteLine("Highscores");
        if (highscores.Count == 0)
        {
            Console.WriteLine("No highscores yet...");
            return;
        }

        int rank = 1;
        foreach (var player in highscores.OrderByDescending(p => p.Score))
        {
            Console.WriteLine($"{rank++}. {player.Name} - {player.Score}");
        }
    }

    public static void ResetHighscores()
    {
        const string filePath = "Highscores.txt";

        if (!File.Exists(filePath) || new FileInfo(filePath).Length == 0)
        {
            Console.WriteLine("No highscores to reset");
            return;
        }

        Console.Write("Are you sure you want to delete all Highscores? [Y]es or [N]o:  ");
        string? confirm = Console.ReadLine();

        if (confirm?.Trim().ToUpper() == "Y")
        {
            File.WriteAllText(filePath, string.Empty);
            Console.WriteLine("All Highscores have been reset!");
        }
        else
        {
            Console.WriteLine("Reset has been cancelled!");
        }

    }

    public void NumberOfGuesses()
    {
        TotalGuesses++;
    }
}
