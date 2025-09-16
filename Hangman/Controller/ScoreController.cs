using Hangman.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Controller
{
    internal class ScoreController
    {
        int gainedPoints = 0;

        int initialScoreValue = 0;

        int timePoints = 0;

        int roundPoints = 0;

        int roundRemainingTries = 0;

        int difficultyVariable = 0;

        DateTime timeStarted;
        
        DateTime timeEnded;

        public int SetPoints(Round currentRound, Score score)
        {
            int calculatedPoints = 0;

            int roundsPoints = currentRound.GetNumberOfRounds() * 100;

            int roundRemainingTries = currentRound.GetTries() * 1000;

            int difficultyVariable = 0;

            switch (currentRound.GetDifficulty())
            {
                case 'H':
                    difficultyVariable = 3;
                    break;
                case 'M':
                    difficultyVariable = 2;
                    break;
                case 'E':
                    difficultyVariable = 1;
                    break;
            }            

            TimeSpan timeSpent = this.timeEnded.Subtract(this.timeStarted);

            int timePoints = 0;

            if (timeSpent < TimeSpan.FromMinutes(3))
            {
                timePoints = 5000;
            }
            else if (timeSpent > TimeSpan.FromMinutes(3) && timeSpent < TimeSpan.FromMinutes(7))
            {
                timePoints = 3000;
            }
            else { timePoints = 1000; }

            calculatedPoints += (roundsPoints + roundRemainingTries + timePoints) * difficultyVariable;
            
            /*For score view only:*/
            this.initialScoreValue += gainedPoints;
            this.gainedPoints = calculatedPoints;            
            this.timePoints = timePoints;
            this.roundPoints = roundsPoints;
            this.roundRemainingTries = roundRemainingTries;
            this.difficultyVariable = difficultyVariable;

            score.SetPoints(calculatedPoints);

            return calculatedPoints; 
        }

        public void SetTimeEnded()
        {
            timeEnded = DateTime.Now;
        }

        public void setTimeStarted()
        {
            timeStarted = DateTime.Now;
        }

        public int GetGainedPoints()
        {
            return gainedPoints;
        }

        public int GetInitialScoreValue()
        {
            return initialScoreValue; 
        }

        public int GetTimePoints()
        {
            return timePoints;
        }

        public int GetRoundPoints()
        {
            return roundPoints;
        }

        public int GetRoundRemainingTries()
        {
            return roundRemainingTries;
        }

        public int GetDifficultyVariable()
        {
            return difficultyVariable;
        }
    }
}
