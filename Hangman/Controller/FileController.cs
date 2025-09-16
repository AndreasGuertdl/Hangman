using Hangman.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Controller
{
    internal class FileController
    {
        public void WritePlayerData(Round round, Score score)
        {
            using (StreamWriter sw = new StreamWriter("Leaderboard.txt", true))
            {
                sw.WriteLine($"{round.GetPlayerUser()},{score.GetPoints().ToString()},{DateTime.Now.ToString("MM/dd/yyyy")}");
            }
        }
    }
}
