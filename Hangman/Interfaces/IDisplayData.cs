using Hangman.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Interfaces
{
    internal interface IDisplayData
    {
        void DisplayInputMessage();

        void DisplayErrorNoInput();

        void DisplayErrorLenght();

        void DisplaySucessfulAttempt(Round round);
    }
}
