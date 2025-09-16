using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hangman.Interfaces;
using Hangman.Model;

namespace Hangman.View
{
    internal class DifficultyView : IDisplayData
    {       
        public void DisplayInputMessage()
        {
            Console.WriteLine("Set the difficulty in which you want to play:\n[1] - Hard   [2] - Medium   [3] - Easy");
        }

        public void DisplayErrorNoInput()
        {
            Console.WriteLine("\nDon't hit 'ENTER' instead of choosing a difficulty...");
        }

        public void DisplayErrorLenght()
        {
            Console.WriteLine("\nPlease, either type '1', '2' or '3' to set your difficulty...");
        }

        public void DisplaySucessfulAttempt(Round round)
        {
            Console.WriteLine("Difficulty set to: " + round.GetDifficulty());
        }
    }
}
