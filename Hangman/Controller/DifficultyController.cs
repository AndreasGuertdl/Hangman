using Hangman.Exceptions;
using Hangman.Interfaces;
using Hangman.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Controller
{
    internal class DifficultyController : ICollectData
    {
        public void CollectData(Round round)
        {
            string difficultyOption = String.Empty;

            difficultyOption = Console.ReadLine();

            if (validateInput(difficultyOption, 1, 3))
            {
                switch (difficultyOption)
                {
                    case "1":
                        round.SetDifficulty('H');
                        break;
                    case "2":
                        round.SetDifficulty('M');
                        break;
                    case "3":
                        round.SetDifficulty('E');
                        break;
                }
            }
        }

        public bool validateInput(string input, int minValue, int maxValue)
        {
            if (input == String.Empty)
            {
                throw new NoUserInput();
            }

            int selectedDifficulty = Int32.Parse(input);

            if (selectedDifficulty < minValue || selectedDifficulty > maxValue)
            {
                throw new WrongUserInput();
            }

            else return true;
        }

    }
}
