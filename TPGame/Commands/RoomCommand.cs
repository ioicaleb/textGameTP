using TPGame.Rooms;
using TPGame.Handlers;
using TPGame.Models;
using TPGame.Dictionaries;
using System.Threading.Tasks;

namespace TPGame.Commands
{
    public static class RoomCommand
    {
        /// <summary>
        /// Verifies that input is a valid room
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        public static bool ConfirmRoom(string target)
        {
            Room room = CollectionsHandler.CheckRoom(target);
            if (room != null)
            {
                if (room.Name == GameState.Current.CurrentLocation.Name)
                {
                    DialogueHandler.PrintLine("You're already there");
                    return false;
                }
                GameState.Current.CurrentLocation = room;
                return true;
            }
            DialogueHandler.PrintLine("Sorry. That's not a place you can go right now.");
            return false;
        }

        /// <summary>
        /// Changes the current location and displays room information
        /// </summary>
        /// <param name="place"></param>
        public static async Task<bool> ChangeRoom(string target)
        {
            if (GameState.Current.InCombat)
            {
                if (!await UserInput.GetBool("Do you want to flee combat? (Y/N) "))
                {
                    return false;
                }
            }
            if (ConfirmRoom(target))
            {
                DialogueHandler.PrintCentered($"{GameState.Current.CurrentLocation.Image}");
                DialogueHandler.PrintLine($"You are now in the {GameState.Current.CurrentLocation.Name}");
                DialogueHandler.PrintLine($"{GameState.Current.CurrentLocation.Description}");
                GameState.Current.InCombat = GameState.Current.CurrentLocation.RollEncounter(); //Rolls to see if a combat encounter begins
                return true;
            }
            else
            {
                return false;
            }
        }

        public static void SearchRoom()
        {
            if (GameState.Current.CurrentLocation.Name == Names.Pantry)
            {
                if (GameState.Current.InCombat)
                {
                    DialogueHandler.PrintLine("You've already got trouble. Take it one at a time, cowboy.");
                }
                else
                {
                    GameState.Current.InCombat = true;
                    CharacterCommand.SpawnEnemy(GameState.Current.CurrentLocation.Name);
                }
            }
            else
            {
                foreach (string i in GameState.Current.CurrentLocation.Interactables)
                {
                    DialogueHandler.PrintLine(i);
                }
                if (GameState.Current.CurrentLocation.Interactables.Count < 1)
                {
                    DialogueHandler.PrintLine("There's nothing you can interact with here. Try using your TOOL BELT to see if there is an item you can USE here.");
                }
            }
        }
    }
}
