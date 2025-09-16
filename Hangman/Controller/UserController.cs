using Hangman.Exceptions;
using Hangman.Interfaces;
using Hangman.Model;
using Hangman.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Controller
{
    internal class UserController : ICollectData
    {
        public void CollectData(Round round)
        {            
            string playerUser = String.Empty;
            playerUser = Console.ReadLine();
            if (validateInput(playerUser, 3, 10))
            {
                round.SetPlayerUser(playerUser);
            }
        }

        public bool validateInput(string input, int minValue, int maxValue)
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
    }
}
