using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Model
{
    public class Round
    {
        string playerUser = String.Empty;

        char difficulty = '\0';

        int tries = 7;

        char currentAttempt = '\0';

        int numberOfRounds = 1;

        public string GetPlayerUser()
        {
            return this.playerUser;
        }

        public void SetPlayerUser(string playerUser)
        {
            this.playerUser = playerUser;
        }

        public char GetDifficulty()
        {
            return this.difficulty;
        }

        public void SetDifficulty(char difficulty)
        {
            this.difficulty = difficulty;
        }

        public int GetTries()
        {
            return this.tries;
        }

        public void SubtractTries()
        {
            this.tries -= 1;
        }
        public void SetTries(int tries)
        {
            this.tries = tries;
        }
        public char GetCurrentAttempt() { return this.currentAttempt; }

        public void SetCurrentAttempt(char c)
        {
            this.currentAttempt = c;
        }

        public int GetNumberOfRounds()
        {
            return this.numberOfRounds;
        }

        public void SetNumberOfRounds()
        {
            this.numberOfRounds += 1;
        }

    }
}
