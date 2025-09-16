using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hangman.Interfaces;
using Hangman.Model;

namespace Hangman.View
{
    internal class UserView : IDisplayData
    {
        public void DisplayInputMessage()
        {         
            Console.Write("Please set your Username!\nIt needs to be between 3 - 10 characters: ");
        }
            
        public void DisplayErrorNoInput()
        {
            Console.WriteLine("\nDon't hit 'ENTER' instead of setting a username...\n");
        }

        public void DisplayErrorLenght()
        {
            Console.WriteLine("\nYour Username of choice is either too big or too short...\n");
        }

        public void DisplaySucessfulAttempt(Round round)
        {
            Console.WriteLine("\nWelcome, " + round.GetPlayerUser() + "!\n");
        }
    }
}
