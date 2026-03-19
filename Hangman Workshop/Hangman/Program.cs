using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] words = { "education", "classes", "remote", "workshop" };
        Random rand = new Random();

        string secretWord = words[rand.Next(words.Length)];
        char[] correctLetters = new char[secretWord.Length];
        List<char> wrongLetters = new List<char>();

        int guessesLeft = 10;

        // Fill with _ for every letter in the secret word
        for (int i = 0; i < correctLetters.Length; i++)
        {
            correctLetters[i] = '_';
        }

        // Main game loop
        while (guessesLeft > 0 && new string(correctLetters) != secretWord)
        {
            Console.Clear();
            Console.WriteLine("Word: " + string.Join(" ", correctLetters));
            Console.WriteLine("Wrong letters: " + string.Join(", ", wrongLetters));
            Console.WriteLine("Guesses left: " + guessesLeft);

            Console.Write("\nEnter a letter or guess the whole word: ");
            string input = Console.ReadLine().ToLower();


            // If input is empty this if statement prevents the program from crashing and prompts the user to enter a valid input
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Please enter a letter! Press any key to proceed.");
                Console.ReadKey();
                continue;
            }

            // Guess whole word
            if (input.Length > 1)
            {
                if (input == secretWord)
                {
                    Console.WriteLine("You win! The word was: " + secretWord);
                    return;
                }
                else
                {
                    Console.WriteLine("Wrong word!");
                    guessesLeft--;
                    Console.ReadKey();
                    continue;
                }
            }

            char guess = input[0];

            // Already guessed
            if (wrongLetters.Contains(guess) || new string(correctLetters).Contains(guess))
            {
                Console.WriteLine("You already guessed that letter!");
                Console.ReadKey();
                continue;
            }

            bool found = false;

            for (int i = 0; i < secretWord.Length; i++)
            {
                if (secretWord[i] == guess)
                {
                    correctLetters[i] = guess;
                    found = true;
                }
            }

            if (!found)
            {
                wrongLetters.Add(guess);
                guessesLeft--;
            }
        }

        Console.Clear();

        if (new string(correctLetters) == secretWord)
        {
            Console.WriteLine(" You win! The word was: " + secretWord);
        }
        else
        {
            Console.WriteLine(" You lost! The word was: " + secretWord);
        }
    }
}