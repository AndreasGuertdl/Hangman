using Hangman.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Controller
{
    internal class WordsController
    {
        string correctWord = String.Empty;

        static List<string> listOfWords = new List<string>();
        
        public WordsController(char selectedDifficulty)
        {
            setWord(selectedDifficulty);            
        }
        public List<string> getListOfWords()
        {
            return listOfWords;
        }
        public string getWord()
        {
            return this.correctWord;
        }
        public void setWord(char selectedDifficulty)
        {
            Random r = new Random();

            while (this.correctWord == String.Empty)
            {                
                int currentLine = 1;
                string pick = null;

                foreach (string line in File.ReadLines("english.txt"))
                {
                    if (r.Next(currentLine) == 0)
                    {
                        pick = line;
                    }
                    ++currentLine;
                }

                if (validateWord(pick, selectedDifficulty))
                {
                    Console.WriteLine("The correct word is: " + pick + "(This is for testing purposes...)");
                    listOfWords.Add(pick);
                    this.correctWord = pick;
                }
            }
        }
        public bool validateWord(string word, char selectedDifficulty)
        {
            if (calculateWordDificulty(word) == selectedDifficulty)
            {
                foreach (string currentWord in listOfWords)
                {
                    if (word == currentWord)
                    {
                        /*Console.WriteLine("This word was already used in this round!");*/
                        return false;
                    }
                }
            }
            else
            {
                /*Console.WriteLine("The word" + word + "is incompatible with the difficulty set by the Player!\nDifficulty set by the player: " + selectedDifficulty);*/
                return false;
            }

            return true;
            
        }
        public char calculateWordDificulty(string word)
        {
            if(word.Length >= 10)
            {
                /*Console.WriteLine("Difficulty of the word: H");*/
                return 'H';
            }
            else if(word.Length >= 7 && word.Length < 10)
            {
                /*Console.WriteLine("Difficulty of the word: M");*/
                return 'M';
            }
            else
            {
                /*Console.WriteLine("Difficulty of the word: E");*/
                return 'E';
            }
        }
    }
}
