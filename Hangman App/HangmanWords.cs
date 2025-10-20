using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman_App;
internal static class HangmanWords
{
    private static List<string> _words = new()  // List of words used ingame
    {
        "Vänersborg",
        "Göteborg",
        "Stockholm",
        "Malmö",
        "Uppsala",
        "Karlstad",
        "Örebro",
        "Lund"
    };

    public static string GetRandomWord()  // Picks a random word
    {
        int index = Random.Shared.Next(_words.Count);
        return _words[index].ToUpper();
    }

    public static void AddWord(string? newWord)  // Adds a new word to the list
    {
        if (string.IsNullOrEmpty(newWord))
        {
            Console.WriteLine();
            Console.WriteLine("No word was entered, returning to title-menu");
            Thread.Sleep(1000);
            return;
        }

        string cleanedWord = newWord.Trim();

        if (_words.Contains(cleanedWord, StringComparer.OrdinalIgnoreCase))
        {
            Console.WriteLine();
            Console.WriteLine("That word already exists.");
            Thread.Sleep(1000);
            return;
        }

        if (!cleanedWord.All(char.IsLetter))
        {
            Console.WriteLine();
            Console.WriteLine("The word can only contain letters.");
            Thread.Sleep(1000);
            return;
        }

        if (cleanedWord.Length < 4)
        {
            Console.WriteLine();
            Console.WriteLine("The word must be at least 4 letters long.");
            Thread.Sleep(1000);
            return;
        }

        _words.Add(cleanedWord);
        Console.WriteLine();
        Console.WriteLine($"Added new word: {cleanedWord}");
    }

    public static void DisplayAllWords()  // Displays all the words
    {
        Console.WriteLine();
        Console.WriteLine("Current word list:");
        foreach (string word in _words)
        {
            Console.WriteLine($"- {word}");
        }
    }
}
