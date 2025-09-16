using Hangman.Controller;
using Hangman.Exceptions;
using Hangman.Model;
using Hangman.View;
using System;

class Program
{
    static void Main(string[] args)
    {
        Round round = new Round();
        
        UserController userChoice = new UserController();

        UserView userView = new UserView();

        /*Loop to get the player's username*/
        while (round.GetPlayerUser() == String.Empty)
        {
            userView.DisplayInputMessage();
            try
            {
                userChoice.CollectData(round);
            }
            catch (WrongUserInput userException)
            {
                userView.DisplayErrorLenght();
            }
            catch (NoUserInput userException)
            {
                userView.DisplayErrorNoInput();
            }
        }

        userView.DisplaySucessfulAttempt(round);

        DifficultyController difficultyChoice = new DifficultyController();

        DifficultyView DifficultyView = new DifficultyView();

        /*Loop to get the player to set the game's difficulty*/
        while (round.GetDifficulty() == '\0')
        {
            DifficultyView.DisplayInputMessage();
            try
            {
                difficultyChoice.CollectData(round);
            }
            catch (WrongUserInput userException)
            {
                DifficultyView.DisplayErrorLenght();
            }
            catch (NoUserInput userException)
            {
                DifficultyView.DisplayErrorNoInput();
            }
        }

        DifficultyView.DisplaySucessfulAttempt(round);

        RoundView roundView = new RoundView();

        RoundController roundController = new RoundController();

        Score score = new Score();

        ScoreController scoreController = new ScoreController();

        ScoreView scoreView = new ScoreView();

        FileController fileController = new FileController();

        /*Loop for the game to continue as long as the player wants AND doesn't Game Over*/
        while (roundController.GetKeepPlaying())
        {
            WordsController correctWord = new WordsController(round.GetDifficulty());

            char[] currentHiddenWord = roundController.CreateArray(correctWord.getWord());

            while (round.GetTries() != 0)
            {
                scoreController.setTimeStarted();

                scoreView.DisplayScore(score);

                roundView.DisplayDifficulty(round);

                roundView.PrintHiddenWord(currentHiddenWord);

                roundView.DisplayInputMessage();

                roundView.DisplayHangman(round.GetTries());

                roundController.SetWordAttempt();

                try
                {
                    if (roundController.PlayCurrentRound(round, correctWord.getWord(), currentHiddenWord))
                    {
                        if (roundController.GetWordAttempt())
                        {
                            roundView.DisplayWordAttempt();

                            if (roundController.CheckWord(round, correctWord.getWord()))
                            {
                                scoreController.SetTimeEnded();

                                roundView.DisplaySucessfulWordAttempt();

                                break;
                            }
                            else { roundView.DisplayUnsuccessfulWordAttempt(round); }
                        }
                        else
                        {
                            scoreController.SetTimeEnded();

                            roundView.DisplaySucessfulAttempt(round);

                            if (roundController.CheckForVictory(currentHiddenWord))
                            {
                                roundView.DisplaySucessfulWordAttempt();

                                break;
                            }
                        }
                    }
                    else
                    {
                        roundView.DisplayUnsuccessfulAttempt(round);
                    }
                }
                catch(WrongUserInput userException)
                {
                    roundView.DisplayErrorLenght();
                }
                catch(NoUserInput userException)
                {
                    roundView.DisplayErrorNoInput();
                }
            }

            scoreController.SetPoints(round, score);

            if ( round.GetTries() == 0)
            {
                scoreView.DisplayCompleteScoreGain(scoreController);
                roundView.DisplayGameOver();
                fileController.WritePlayerData(round, score);
                scoreView.DisplayFinalScoreScreen();
                break;
            }
            /*Asks if player wants to play another round only if they didn't Game Over*/
            if (round.GetTries() != 0)
            {
                roundView.DisplayChoiceKeepPlaying();

                roundController.SetKeepPlaying();

                if (!roundController.GetKeepPlaying())
                {
                    roundView.DisplayFarewell();                    
                    fileController.WritePlayerData(round, score);
                    scoreView.DisplayFinalScoreScreen();
                    break;
                }
                else
                {
                    scoreView.DisplayCompleteScoreGain(scoreController);
                    round.SetNumberOfRounds();
                    round.SetTries(7);
                }
            }
        }       
    }
}

