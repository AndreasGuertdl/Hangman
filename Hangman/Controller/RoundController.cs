using Hangman.Exceptions;
using Hangman.Interfaces;
using Hangman.Model;
using Hangman.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Controller
{
    internal class RoundController
    {
        bool keepPlaying = true;

        bool wordAttempt = false;

        public bool GetWordAttempt()
        {
            return wordAttempt;
        }

        public void SetWordAttempt()
        {
            this.wordAttempt = false;
        }

        public bool GetKeepPlaying()
        {
            return this.keepPlaying;
        }

        public void SetKeepPlaying()
        {
            int keepPlayin = Int32.Parse(Console.ReadLine());

            if (keepPlayin == 1)
            {
                this.keepPlaying = true;
            }
            else { this.keepPlaying = false; }
        }

        public bool PlayCurrentRound(Round currentRound, string correctWord, char[] currentHiddenWord)
        {
            string currentGuess = CollectData(currentRound);
            
            if(currentGuess == "1")
            {
                this.wordAttempt = true;
                return true;
            }

            if(CheckIfCorrect(currentRound, correctWord, currentHiddenWord))
            {
                return true;
            }
            else
            {
                currentRound.SubtractTries();
                return false;
            }                 
        }

        /*Collects player guess and validates with validateInput()*/
        public string CollectData(Round round)
        {            
            string currentGuess = String.Empty;
            round.SetCurrentAttempt('\0');

            currentGuess = Console.ReadLine();

            if (ValidateInput(currentGuess, 0, 1))
            {
                round.SetCurrentAttempt(Char.Parse(currentGuess));
            }

            return currentGuess;
        }

        public bool ValidateInput(string input, int minValue, int maxValue)
        {
            if (input == String.Empty)
            {
                throw new NoUserInput();
            }

            else if (input.Length < minValue || input.Length > maxValue)
            {
                throw new WrongUserInput();
            }

            return true;
        }

        /*Checks if the letter inputed by the player is in the correct word*/
        public bool CheckIfCorrect(Round round, string correctWord, char[] hiddenWord)
        {
            bool correctGuess = false;

            for (int i = 0; i < correctWord.Length; i++)
            {
                if(correctWord[i] == round.GetCurrentAttempt())
                {
                    /*If correct, substitute the empty element in the hidden word array to display the correct letters*/
                    InsertCorrectAttempt(hiddenWord, i, round);
                    correctGuess = true;
                }
            }

            return correctGuess;
        }

        /*Substitute the empty element in the hidden word array to display the correct letters*/
        public void InsertCorrectAttempt(char[] hiddenWord, int index, Round round)
        {
            hiddenWord[index] = round.GetCurrentAttempt();
        }

        public bool CheckWord(Round currentRound, string correctWord)
        {
            string wordGuess = Console.ReadLine();

            if(wordGuess == correctWord)
            {
                return true;
            }
            else
            {
                currentRound.SubtractTries();
                return false;
            }
        }

        public bool CheckForVictory(char[] hiddenWord)
        {
            foreach (char c in hiddenWord)
            {
                if (c == '\0')
                {
                    return false;
                }
            }
            return true;
        }

        /*Creates an char[] from the correct word that the player needs to guess*/
        public char[] CreateArray(string word)
        {            
            word = word.ToLower();
            char[] charArray = new char[word.Length];

            foreach (char c in charArray)
            {
                charArray.Append('\0');
            }

            return charArray;
        }
    }
}
