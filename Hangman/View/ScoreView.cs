using Hangman.Controller;
using Hangman.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.View
{
    internal class ScoreView
    {
        public void DisplayScore(Score score)
        {
            Console.WriteLine($"\nSCORE: {score.GetPoints()}");
        }

        public void DisplayScoreGain(ScoreController scoreController)
        {
            Console.WriteLine($"\nSCORE: {scoreController.GetInitialScoreValue()}\n      +{scoreController.GetGainedPoints()}");
        }

        public void DisplayCompleteScoreGain(ScoreController scoreController)
        {
            Console.WriteLine($"\nSCORE:                      {scoreController.GetInitialScoreValue()}" +
                $"\nTIME BONUS:                 +{scoreController.GetTimePoints()}" +
                $"\nROUND BONUS:                 +{scoreController.GetRoundPoints()}" +
                $"\nREMAINING LIVES BONUS:      +{scoreController.GetRoundRemainingTries()}" +
                $"\nDIFFICULTY MULTI:              x{scoreController.GetDifficultyVariable()}" +
                $"\nTOTAL:                       {scoreController.GetGainedPoints()}");
        }

        public void DisplayFinalScoreScreen()
        {
            using (StreamReader sr = new StreamReader("Leaderboard.txt", true))
            {
                Console.WriteLine("\nLEADERBOARDS:\n");
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] playerInfo = line.Split(",");
                    Console.WriteLine($"\n{playerInfo[0]}................{playerInfo[1]}\n{playerInfo[2]}");
                }
            }
        }
    }
}
