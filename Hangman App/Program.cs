using System.Numerics;

namespace Hangman_App;

internal class Program
{
    static double _difficulty;
    static int MaxGuesses;
    static PlayerInfo _player = null!;

    static string _secretWord = null!;
    static char[] _maskedWord = null!;
    static HashSet<char> _guessedLetters = new HashSet<char>();

    static void Main(string[] args)
    {
        TitleMenu();
    }

    private static void TitleMenu() // Menu
    {
        int choice = 0;

        do
        {
            Console.Clear();
            Welcome();
            WriteLineBreak(1);
            Console.WriteLine(@"
1. Start Game
2. View Highscores
3. Add New Word
4. Reset Highscores
5. Exit
");
            WriteLineBreak(1);
            Console.Write("Choose an option (1-5): ");
            string? input = Console.ReadLine();
            WriteLineBreak(1);

            if (int.TryParse(input, out choice))
            {
                switch (choice)
                {
                    case 1:
                        Console.Clear();
                        InitializingLogo();
                        Console.Clear();
                        MainGame();
                        break;

                    case 2:
                        Console.Clear();
                        HighScoreLogo();
                        WriteLineBreak(1);
                        PlayerInfo.ShowHighscores();
                        WriteLineBreak(2);
                        Console.WriteLine("Press any key to return to main menu... ");
                        Console.ReadKey(true);
                        break;

                    case 3:
                        Console.Clear();
                        AddNewWord();
                        break;

                    case 4:
                        Console.Clear();
                        ResetLogo();
                        WriteLineBreak(1);
                        PlayerInfo.ResetHighscores();
                        Thread.Sleep(2000);
                        break;

                    case 5:
                        DramaticEffectLine("Exiting the game", 10);
                        Thread.Sleep(2000);
                        Environment.Exit(0);
                        break;

                    default:
                        DramaticEffectLine("Invalid choice, please select a valid option.", 10);
                        Thread.Sleep(2000);
                        break;
                }
            }
            else
            {
                DramaticEffectLine("Invalid input, please enter a number.", 10);
                Thread.Sleep(1000);
            }

        } while (choice != 5);
    }


    private static void AddNewWord() // Adds a new word to the game (Not saved permanently)
    {
        WordLogo();
        WriteLineBreak(1);
        HangmanWords.DisplayAllWords();
        WriteLineBreak(1);
        DramaticEffect("Enter a new word to add to the game or press enter to return: ", 10);
        string? newWord = Console.ReadLine();

        HangmanWords.AddWord(newWord!);
        Thread.Sleep(1500);
    }


    private static void MainGame() // Main game
    {
        _guessedLetters.Clear();
        Logo();
        AskForPlayersName();
        Difficulty();
        InItSecretWord();

        AskForLetter();
        GameOver();
        EndMessage();
        TitleMenu();
    }


    public static void Difficulty()  // Asks the player to choose a difficulty level
    {
        int difficulty = 0;

        do
        {
            DramaticEffectLine("Pick a difficulty: ", 20);
            DramaticEffectLine("1 - Beginner - 25 Wrong Guess Allowed", 10);
            DramaticEffectLine("2 - Easy ----- 12 Wrong Guess Allowed", 10);
            DramaticEffectLine("3 - Medium ---- 6 Wrong Guess Allowed", 10);
            DramaticEffectLine("4 - Hard ------ 3 Wrong Guess Allowed", 10);
            DramaticEffectLine("5 - Nightmare - 1 Wrong Guess Allowed", 10);
            Console.WriteLine();

            DramaticEffect("Difficulty: ", 10);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value))
                difficulty = value;
            
            else
            {
                difficulty = 3;
                WriteLineBreak(1);
                DramaticEffectLine("Invalid input, setting difficulty to 3 (Medium)", 20);
            }    
        
        } while (difficulty < 1 || difficulty > 5);

        string[] strings = { "Beginner", "Easy", "Medium", "Hard", "Nightmare" };

        switch (difficulty)
        {
            case 1:
                MaxGuesses = 25;
                _difficulty = 1.0;
                break;
            case 2:
                MaxGuesses = 12;
                _difficulty = 1.5;
                break;
            case 3:
                MaxGuesses = 6;
                _difficulty = 2.0;
                break;
            case 4:
                MaxGuesses = 3;
                _difficulty = 3;
                break;
            case 5:
                MaxGuesses = 1;
                _difficulty = 5;
                break;
        }


        Console.WriteLine();
        DramaticEffectLine($"You picked {strings[difficulty-1]}, you have {MaxGuesses} wrong guesses allowed!", 20);
        Thread.Sleep(2000);
    }

    static void InItSecretWord()  // Initializes the secret word from the class
    {
        _secretWord = HangmanWords.GetRandomWord();
        _maskedWord = new char[_secretWord.Length];
        Array.Fill(_maskedWord, '-');
    }

    static string AskForPlayersName()  // Asks for and validates the player's name
    {
        do
        {
            WriteLineBreak(1);
            DramaticEffect("Name: ", 20);
            _player = new PlayerInfo(Console.ReadLine()!);
            Console.WriteLine();
            
            if (_player.Name!.Length < 2)
            {
                DramaticEffectLine("Player name is too short, please enter a name with at least 2 characters.", 10);
                Thread.Sleep(1000);
                Console.Clear();
                Welcome();
            }
        } 
        while (_player.Name!.Length < 2);
       
        return _player.Name;
    }

    public static void DisplayMaskedWord()  // Displays the masked secret word
    {

        WriteLineBreak(2);
        Console.Write($"Secret Word: ");

        foreach (char c in _maskedWord)
        {
            Console.Write(c);
            Thread.Sleep(50);
        }

        WriteLineBreak(2);
    }


    static void AskForLetter()  // Main game loop for asking the player to guess letters
    {
        do
        {
            Console.Clear();
            Logo();
            DisplayMaskedWord();
            WriteLineBreak(1);
            DramaticEffectLine($"Guessed Letters: {string.Join(", ", _guessedLetters)}", 10);
            WriteLineBreak(1);
            DramaticEffectLine($"You have {_player.TotalGuesses} wrong guesses out of {MaxGuesses} allowed.", 10);

            WriteLineBreak(1);
            Console.Write("Guess a letter: ");
            char guessedChar = char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine();

            bool correctGuess = false;

            if (!char.IsLetter(guessedChar))
            {
                WriteLineBreak(2);
                DramaticEffectLine("Invalid input, please enter a letter.", 10);
                WriteLineBreak(2);
                Thread.Sleep(1000);
                continue;
            }

            if (_guessedLetters.Contains(guessedChar))
            {
                WriteLineBreak(2);
                DramaticEffectLine("You have already guessed that letter, try again.", 10);
                WriteLineBreak(2);
                Thread.Sleep(1000);
                continue;
            }

            _guessedLetters.Add(guessedChar);

            for (int i = 0; i < _secretWord.Length; i++)
            {
                if (guessedChar == _secretWord[i])
                {
                    _maskedWord[i] = guessedChar;
                    correctGuess = true;
                }
            }

            if (!correctGuess)
            {
                _player.NumberOfGuesses();
                WriteLineBreak(2);
                DramaticEffectLine("Wrong guess!", 10);
                WriteLineBreak(2);
                Thread.Sleep(1000);
            }
            else
            {
                WriteLineBreak(2);
                DramaticEffectLine("Correct guess!", 10);
                WriteLineBreak(2);
                Thread.Sleep(1000);
            }

        } while (!SecretWordFullyExposed() && _player.TotalGuesses < MaxGuesses);
            
        
    }


    private static bool SecretWordFullyExposed()  // Checks if the secret word is fully exposed
    {
        string masked = new string(_maskedWord);
        return masked == _secretWord;
    }

    public static void GameOver()  // Displays the game over message
    {
        Console.Clear();

        if (SecretWordFullyExposed())
        {
            DramaticEffectLine($"Congratulations {_player.Name}, you guessed the word {_secretWord} correctly!", 10);
            WriteLineBreak(2);

            int basePoints = MaxGuesses - _player.TotalGuesses;
            int points = (int)(basePoints * _difficulty);

            _player.AddScore(points);
            PlayerInfo.SaveHighScore(_player);

            WriteLineBreak(1);
            PlayerInfo.ShowHighscores();
            WriteLineBreak(1);

        }
        else
        {
            WriteLineBreak(2);
            DramaticEffectLine($"Unfortunately {_player.Name}, you did not guess the word correctly.", 10);
            WriteLineBreak(1);
            DramaticEffectLine($"The secret word was {_secretWord}", 10);
            WriteLineBreak(2);
        }

        DramaticEffectLine($"You guessed the following letters: {string.Join(", ", _guessedLetters)}", 10);
    }

    static void DramaticEffectLine(string text, int delay)  // Writes text with a dramatic effect
    {
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(delay);
        }
        Console.WriteLine();
    }
    static void DramaticEffect(string text, int delay)  // Writes text with a dramatic effect
    {
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(delay);
        }
    }
    private static void WriteLineBreak(int numberOf)  // Writes the desired number of line breaks
    {
        for (int i = 0; i < numberOf; i++)
        {
            Console.WriteLine();
        }
    }
    private static void Welcome()  // Displays the welcome message
    {
        Console.WriteLine(@"
         _    _      _                            _____       _   _                                         
        | |  | |    | |                          |_   _|     | | | |                                        
        | |  | | ___| | ___ ___  _ __ ___   ___    | | ___   | |_| | __ _ _ __   __ _ _ __ ___   __ _ _ __  
        | |/\| |/ _ \ |/ __/ _ \| '_ ` _ \ / _ \   | |/ _ \  |  _  |/ _` | '_ \ / _` | '_ ` _ \ / _` | '_ \ 
        \  /\  /  __/ | (_| (_) | | | | | |  __/   | | (_) | | | | | (_| | | | | (_| | | | | | | (_| | | | |
         \/  \/ \___|_|\___\___/|_| |_| |_|\___|   \_/\___/  \_| |_/\__,_|_| |_|\__, |_| |_| |_|\__,_|_| |_|
                                                                                 __/ |                      
                                                                                |___/                           
        ");
        Thread.Sleep(500);
    }
    private static void InitializingLogo()
    {
        Console.WriteLine(@"
         _____         _  _    _         _  _       _               
        |_   _|       (_)| |  (_)       | |(_)     (_)              
          | |   _ __   _ | |_  _   __ _ | | _  ____ _  _ __    __ _ 
          | |  | '_ \ | || __|| | / _` || || ||_  /| || '_ \  / _` |
         _| |_ | | | || || |_ | || (_| || || | / / | || | | || (_| |
         \___/ |_| |_||_| \__||_| \__,_||_||_|/___||_||_| |_| \__, |
                                                               __/ |
                                                              |___/ 
");
        WriteLineBreak(2);
        DramaticEffectLine("- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -", 30);
        Thread.Sleep(500);
    }
    private static void WordLogo()  // AddNewWord Logo
    {
        Console.WriteLine(@"
          ___      _     _    _   _                  _    _               _ 
         / _ \    | |   | |  | \ | |                | |  | |             | |
        / /_\ \ __| | __| |  |  \| | _____      __  | |  | | ___  _ __ __| |
        |  _  |/ _` |/ _` |  | . ` |/ _ \ \ /\ / /  | |/\| |/ _ \| '__/ _` |
        | | | | (_| | (_| |  | |\  |  __/\ V  V /   \  /\  / (_) | | | (_| |
        \_| |_/\__,_|\__,_|  \_| \_/\___| \_/\_/     \/  \/ \___/|_|  \__,_|
");
    }

    private static void HighScoreLogo()  // Highscore Logo
    {
        Console.WriteLine(@"
         _   _  _         _                                   
        | | | |(_)       | |                                  
        | |_| | _   __ _ | |__   ___   ___   ___   _ __   ___ 
        |  _  || | / _` || '_ \ / __| / __| / _ \ | '__| / _ \
        | | | || || (_| || | | |\__ \| (__ | (_) || |   |  __/
        \_| |_/|_| \__, ||_| |_||___/ \___| \___/ |_|    \___|
                    __/ |                                     
                   |___/                                      
");
    }
    private static void ResetLogo()  // Highscore Logo
    {
        Console.WriteLine(@"
        ______                   _     _   _  _         _                                        
        | ___ \                 | |   | | | |(_)       | |                                       
        | |_/ /  ___  ___   ___ | |_  | |_| | _   __ _ | |__   ___   ___   ___   _ __   ___  ___ 
        |    /  / _ \/ __| / _ \| __| |  _  || | / _` || '_ \ / __| / __| / _ \ | '__| / _ \/ __|
        | |\ \ |  __/\__ \|  __/| |_  | | | || || (_| || | | |\__ \| (__ | (_) || |   |  __/\__ \
        \_| \_| \___||___/ \___| \__| \_| |_/|_| \__, ||_| |_||___/ \___| \___/ |_|    \___||___/
                                                  __/ |                                          
                                                 |___/                                           
");
    }



    private static void Logo()  // Displays the game logo
    {
        Console.WriteLine(@"
         _   _                                         
        | | | |                                        
        | |_| | __ _ _ __   __ _ _ __ ___   __ _ _ __  
        |  _  |/ _` | '_ \ / _` | '_ ` _ \ / _` | '_ \ 
        | | | | (_| | | | | (_| | | | | | | (_| | | | |
        \_| |_/\__,_|_| |_|\__, |_| |_| |_|\__,_|_| |_|
                            __/ |                      
                           |___/                       
        ");
    }
    private static void EndMessage()  // Displays the end message
    {
        WriteLineBreak(2);
        Console.WriteLine(@"
         _____ _                 _           __            ______ _             _             
        |_   _| |               | |         / _|           | ___ \ |           (_)            
          | | | |__   __ _ _ __ | | _____  | |_ ___  _ __  | |_/ / | __ _ _   _ _ _ __   __ _ 
          | | | '_ \ / _` | '_ \| |/ / __| |  _/ _ \| '__| |  __/| |/ _` | | | | | '_ \ / _` |
          | | | | | | (_| | | | |   <\__ \ | || (_) | |    | |   | | (_| | |_| | | | | | (_| |
          \_/ |_| |_|\__,_|_| |_|_|\_\___/ |_| \___/|_|    \_|   |_|\__,_|\__, |_|_| |_|\__, |
                                                                           __/ |         __/ |
                                                                          |___/         |___/
        ");

        Thread.Sleep(1000);

        WriteLineBreak(4);
        Console.WriteLine("You will return to the Main menu!");

        Thread.Sleep(5000);
    }

}
