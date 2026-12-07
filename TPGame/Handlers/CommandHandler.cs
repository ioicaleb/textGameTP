using TPGame.Models;
using System;
using System.IO;

namespace TPGame.Handlers
{
    public static class CommandHandler
    {

        /// <summary>
        /// Displays the title, displays opening monologue, prompts user for tutorial, and handles main gameplay loop
        /// </summary>
        public static void StartGame()
        {
            Enum defaultCBG = Console.BackgroundColor;
            Enum defaultCFG = Console.ForegroundColor;
            GameState.NewGame();
#if RELEASE
            DialogueHandler.Title();
            DialogueHandler.OpeningMonologue();
            Console.ReadKey();
            Console.Clear();
#endif
            try
            {
                if (UserInput.GetBool("Do you want a tutorial?: "))
                {
                     new TutorialHandler().Teach();
                }
                else
                {
                    DialogueHandler.PrintLine("I understand. Let's just drop you right into it.");
                    DialogueHandler.AddPause(600);
                    Console.Clear();
                    DialogueHandler.PrintLine("You hop out of your bed. You're in your master bedroom.");
                    Console.WriteLine();
                }

                while (!GameState.Current.GameOver)
                {
                    InputHandler.HandleAction(UserInput.GetAction());
                    DialogueHandler.PrintLine("");
                }
            }
            catch (EndOfStreamException)
            {
                // The input closed (Ctrl+D, or a script ran out of commands), so nobody can play on.
                DialogueHandler.PrintLine("");
                DialogueHandler.PrintLine("No more input. Thanks for playing!");
                GameState.Current.GameOver = true;
            }

            Console.BackgroundColor = (ConsoleColor)defaultCBG;
            Console.ForegroundColor = (ConsoleColor)defaultCFG;
        }

        /// <summary>
        /// Display win game text and end game
        /// Returns player to start screen
        /// </summary>
        public static void WinGame()
        {
            DialogueHandler.PrintLine($"Congratulations! You have answered the age old question! It took {GameState.Current.Player.GetLicks()} licks to get to the center of yourself.");
            DialogueHandler.PrintLine("Thanks for playing! To quit out of the game, press enter.");
            Console.ReadLine();
            DialogueHandler.PrintLine("Bye! Have a good one!");
            DialogueHandler.AddPause(600);
            GameState.Current.GameOver = true;
            Console.Clear();
        }

        /// <summary>
        /// Display fail condition text and end game
        /// Returns player to start screen
        /// </summary>
        public static void LoseGame()
        {
            DialogueHandler.PrintLine("Your head aches.");
            DialogueHandler.AddPause(300);
            DialogueHandler.PrintLine("Your vision blurs.");
            DialogueHandler.AddPause(300);
            DialogueHandler.PrintLine("Every muscle in your body spasms and twitches.");
            DialogueHandler.AddPause(300);
            DialogueHandler.PrintLine("You collapse to the ground. Your sugar level is too high! It's a sugar crash!");
            DialogueHandler.PrintLine("You can't go on. You'll have to start over and try again.");
            DialogueHandler.AddPause(300);
            DialogueHandler.PrintLine("Sorry, but your game is over. Press Enter to quit.");
            Console.ReadLine();
            DialogueHandler.PrintLine("Bye! Thanks for playing!");
            GameState.Current.GameOver = true;
        }

        /// <summary>
        /// Ends the game prematurely
        /// </summary>
        public static void QuitGame()
        {
            if (UserInput.GetBool("Are you sure you want to quit the game?\nThere are no save games. You'd have to start over. Y/N: "))
            {
                DialogueHandler.PrintLine("Bye! Thanks for playing!");
                GameState.Current.GameOver = true;
            }
        }
    }
}
