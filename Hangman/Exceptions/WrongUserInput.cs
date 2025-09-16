using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Exceptions
{
    internal class WrongUserInput : Exception
    {
        public void WrongUserInputMessage()
        {
            Console.WriteLine("\nYou can only input 1 letter at a time, don't try to cheat!\n");
        }
    }
}
