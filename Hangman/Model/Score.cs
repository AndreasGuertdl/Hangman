using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Model
{
    internal class Score
    {
        int points;

        public void SetPoints(int scoreValue)
        {
            this.points += scoreValue;
        }

        public int GetPoints()
        {
            return this.points;
        }
    }
}
