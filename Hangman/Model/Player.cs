using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Model
{
    internal class Player
    {
        string nick;

        public int tries;

        static int playerId = 0;

        public Player(string nick)
        {
            this.nick = nick;
            this.tries = 6;
            playerId += 1;
        }
    }
}
