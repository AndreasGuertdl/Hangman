using Hangman.Interfaces;
using Hangman.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.View
{
    internal class RoundView : IDisplayData
    {
        public void DisplayInputMessage()
        {
            Console.WriteLine("\nInput your guess!\nOr, if you want to guess the word right away, press [1]!");
        }

        public void DisplayErrorNoInput()
        {
            Console.WriteLine("\nPlease, input a letter so we can play the game...\n"); 
        }

        public void DisplayErrorLenght()
        {
            Console.WriteLine("\nYou can only input 1 letter at a time, don't try to cheat!\n");
        }

        public void DisplaySucessfulAttempt(Round round)
        {
            Console.WriteLine($"\nYeah! You got a letter right, {round.GetPlayerUser()}!!!!!\n");
        }

        public void DisplayUnsuccessfulAttempt(Round round)
        {
            Console.WriteLine($"\nThe letter: {round.GetCurrentAttempt()} is not in this word!\nRemaining Lives: {round.GetTries()}\n");
        }

        public void DisplayWordAttempt()
        {
            Console.Write("Do you know the correct word?\nGo ahead, then, let's see if you are right!\nInput the word you think it is: ");
        }

        public void DisplaySucessfulWordAttempt()
        {
            Console.WriteLine("\nGood job, you sucessfuly guessed the correct word!\n");
        }
        public void DisplayUnsuccessfulWordAttempt(Round round)
        {
            Console.WriteLine($"\nToo bad! You didn't get the word right.\nRemaining Lives: {round.GetTries()}\n");
        }
        public void DisplayChoiceKeepPlaying()
        {
            Console.WriteLine("Are you up for another round? Press:\n[1]To play again   [0]To stop playing");
        }

        public void DisplayGameOver()
        {
            Console.WriteLine("\n!!!GAME OVER!!!\n");
        }

        public void DisplayFarewell()
        {
            Console.WriteLine("\nThank you for playing!\n");
        }

        public void DisplayDifficulty(Round round)
        {
            Console.WriteLine($"Difficulty: {round.GetDifficulty()}\n");
        }
        public void DisplayHangman(int attempts)
        {            
            switch (attempts)
            {
                case 7:
                    Console.WriteLine(" ----------\n |\n |\n |\n |\n |\n----------------------");
                    break;
                case 6:
                    Console.WriteLine("----------\n |\n |      |\n |\n |\n |\n---------------------- ");
                    break;
                case 5:
                    Console.WriteLine("----------\n |\n |      |\n |     /\n |\n |\n---------------------- ");
                    break;
                case 4:
                    Console.WriteLine("----------\n |\n |      |\n |     / \\\n |\n |\n---------------------- ");
                    break;
                case 3:
                    Console.WriteLine("----------\n |\n |     /|\n |     / \\\n |\n |\n---------------------- ");
                    break;
                case 2:
                    Console.WriteLine("----------\n |\n |     /|\\\n |     / \\\n |\n |\n---------------------- ");
                    break;
                case 1:
                    Console.WriteLine("----------\n |      O\n |     /|\\\n |     / \\\n |\n |\n---------------------- ");
                    break;
            }
        }

        public void PrintHiddenWord(char[] charArray)
        {
            foreach (char c in charArray)
            {
                Console.Write($"[{c}]");
            }
        }
    }
}
