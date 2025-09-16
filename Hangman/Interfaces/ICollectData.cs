using Hangman.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Interfaces
{
    public interface ICollectData
    {
        void CollectData(Round round);
        bool validateInput(string input, int minValue, int maxValue);
    }
}
