using System;
using System.IO;
using TPGame.Handlers;

namespace TPGame.Models
{
    public static class UserInput
    {
        /// <summary>
        /// Prints message and prompts user for string input
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static string GetString(string message)
        {
            DialogueHandler.Print(message + " ");
            return ReadRequired("Please enter a response: ");
        }

        /// <summary>
        /// Prompts the user for action, breaks down space separated input
        /// First word = Command
        /// Second word = Target
        /// </summary>
        /// <returns></returns>
        public static InputAction GetAction() => GetAction("What do you do?: ");

        public static InputAction GetAction(string message)
        {
            DialogueHandler.Print(message);
            string input = ReadRequired("Please enter a command: ").ToLower();
            string[] inputSplit = input.Split(" ");
            return new InputAction(inputSplit);
        }

        /// <summary>
        /// Displays message and prompts user for yes or no response
        /// Keeps asking until the answer is Y, YES, N or NO
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static bool GetBool(string message)
        {
            while (true)
            {
                DialogueHandler.Print(message);
                string input = ReadRequired("Please enter Y or N: ").ToLower();
                if (input == "y" || input == "yes")
                {
                    return true;
                }
                else if (input == "n" || input == "no")
                {
                    return false;
                }
                DialogueHandler.PrintLine("Invalid input. Please try again");
            }
        }

        /// <summary>
        /// Reads one line of input, asking again with retryMessage until something other than blank space is typed.
        /// ReadLine() returns null only when the input has ended (Ctrl+D, or a script or test ran out of lines).
        /// Nothing more can ever be typed then, so asking again would loop forever: throw instead, and let StartGame end the game.
        /// </summary>
        /// <param name="retryMessage">shown when the player enters nothing</param>
        /// <returns>the trimmed input</returns>
        private static string ReadRequired(string retryMessage)
        {
            string input = GameState.IO.ReadLine();
            while (input != null && input.Trim() == "")
            {
                DialogueHandler.Print(retryMessage);
                input = GameState.IO.ReadLine();
            }
            if (input == null)
            {
                throw new EndOfStreamException("The input ended before the game did.");
            }
            return input.Trim();
        }
    }
}




