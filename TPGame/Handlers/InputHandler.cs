using TPGame.Commands;
using TPGame.Models;
using TPGame.Dictionaries;
using System.Threading.Tasks;

namespace TPGame.Handlers
{
    public static class InputHandler
    {

        /// <summary>
        /// Checks action and redirects to appropriate command
        /// </summary>
        /// <param name="action">command and target to be redirected</param>
        public static async Task HandleAction(InputAction action)
        {
            switch (action.Command)
            {
                case "lick":
                    GameState.Current.InCombat = CharacterCommand.AttackEnemy(GameState.Current.InCombat);
                    break;
                case "move":
                    while(action.Target == "" || action.Target == null)
                    {
                        action.Target = await UserInput.GetString("Please specify a room to move to.");
                    }
                    if (await RoomCommand.ChangeRoom(action.Target) && GameState.Current.InCombat && !GameState.Current.CurrentLocation.BossDefeated)
                    {
                        CharacterCommand.SpawnEnemy(GameState.Current.CurrentLocation.Name);
                    }
                    break;
                case "map":
                    CollectionsHandler.ListRooms();
                    break;
                case "check":
                    await StuffCommand.CheckItem(action.Target);
                    break;
                case "open":
                case "use":
                    await StuffCommand.UseItem(action.Target, GameState.Current.CurrentLocation);
                    break;
                case "take":
                case "grab":
                case "get":
                    await StuffCommand.GetItem(action.Target, GameState.Current.CurrentLocation);
                    break;
                case "help":
                    CollectionsHandler.ListInputs();
                    break;
                case "hint":
                    Hints.DisplayHints();
                    break;
                case "quit":
                     await CommandHandler.QuitGame();
                    break;
                case "search":
                    if (action.Target == "" || action.Target == null || CollectionsHandler.VerifyRoom(char.ToUpper(action.Target[0]) + action.Target.Substring(1)))
                    {
                        RoomCommand.SearchRoom();
                    }
                    else
                    {
                        DialogueHandler.RespondWithJokes(action.Target);
                    }
                    break;
                case "sugar":
                    DialogueHandler.PrintLine($"Your sugar level is currently {GameState.Current.Player.GetSugar()}%");
                    break;
                default: //Handles unrecognized inputs
                    DialogueHandler.PrintLine("Sorry. I didn't catch that. Please try again.");
                    break;
            }
        }

        public static void EnterRoom(string roomName)
        {
            DialogueHandler.PrintCentered(GameState.Current.CurrentLocation.Image);
            DialogueHandler.PrintLine(GameState.Current.CurrentLocation.Description);
            CharacterCommand.SpawnEnemy(roomName);
            GameState.Current.InCombat = true;
        }

        public static async Task CreateSendAction(string[] input)
        {
            InputAction action = new(input);
            await HandleAction(action);
        }
    }
}
