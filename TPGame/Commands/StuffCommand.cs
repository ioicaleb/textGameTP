using TPGame.Handlers;
using TPGame.Models;
using TPGame.Rooms;
using TPGame.Items;
using TPGame.Dictionaries;
using System.Threading.Tasks;

namespace TPGame.Commands
{
    public static class StuffCommand
    {
        /// <summary>
        /// Verifies target and item before displaying item description
        /// </summary>
        /// <param name="target"></param>
        public static async Task CheckItem(string target)
        {
            target ??= await UserInput.GetString("What item do you want to check?");
            Item item = CollectionsHandler.CheckInventory(target);
            if (item != null)
            {
                DialogueHandler.PrintLine(item.Description);
                if (item.Name == Names.WaterBottle)
                {
                    DialogueHandler.PrintLine(((WaterBottle)item).WaterLevel > 0 ? $"You estimate that it has enough water to reduce your sugar level by about {((WaterBottle)item).WaterLevel}%" : "The bottle is empty. You should see if there's any water around.");

                }
            }
            else
            {
                target = HandleBedAndSink(target);
                Interactable interactable = CollectionsHandler.VerifyInteractable(target);
                if (interactable != null && GameState.Current.CurrentLocation.Interactables.Contains(target))
                {
                    DialogueHandler.PrintLine(interactable.Description);
                }
                else
                {
                    DialogueHandler.PrintLine($"You don't have {(target.EndsWith('s') ? "any" : "a")} {target}.");
                }
            }
        }

        /// <summary>
        /// Verifies input and checks usability of item before completing items use function
        /// </summary>
        /// <param name="target">action target</param>
        /// <param name="currentLocation">room item is being used</param>
        public static async Task UseItem(string target, Room currentLocation)
        {
            target ??= await UserInput.GetString("What item do you want to use?");
            Item item = CollectionsHandler.CheckInventory(target);
            if (item != null)
            {
                if (currentLocation.UsableItems.Contains(target) && !item.Hide)
                {
                    item.UseItem();
                }
                else if (GameState.Current.CurrentLocation.Locked)
                {
                    if (GameState.Current.CurrentLocation.Name == Names.Basement)
                    {
                        DialogueHandler.PrintLine("It's too dark to see anything. You need to find a light source.");
                    }
                    else
                    {
                        DialogueHandler.PrintLine("You need to get in the room first.");
                    }
                }
                else
                {
                    DialogueHandler.PrintLine($"You can't use your {item.Name} here.");
                }
            }
            else
            {
                target = HandleBedAndSink(target);
                Interactable interactable = CollectionsHandler.VerifyInteractable(target);
                if (interactable != null)
                {
                    if (currentLocation.Interactables.Contains(target))
                    {
                        interactable.UseInteractable();
                    }
                    else
                    {
                        DialogueHandler.PrintLine($"You can't find a {interactable.Name} here.");
                    }
                }
                else
                {
                    DialogueHandler.PrintLine($"You don't have {(target.EndsWith('s') ? "any" : "a")} {target}.");
                }
            }
        }

        /// <summary>
        /// Verifies input and item availability before adding item to inventory
        /// </summary>
        /// <param name="target"></param>
        /// <param name="currentLocation"></param>
        public static async Task GetItem(string target, Room currentLocation)
        {
            target ??= await UserInput.GetString("What item do you want to take?");
            Item item = CollectionsHandler.VerifyItem(target);
            if (item != null)
            {
                if (currentLocation.GetItems.Contains(item.Name))
                {
                    if (!CollectionsHandler.VerifyInventory(Names.ToolBelt))
                    {
                        if (item.Name == Names.ToolBelt || (item.Name == Names.HintList && !CollectionsHandler.VerifyInventory(Names.HintList)))
                        {
                            item.GetItem();
                            CollectionsHandler.AddInventory(item);
                            currentLocation.GetItems.Remove(item.Name);
                        }
                        else
                        {
                            DialogueHandler.PrintLine("You forgot to get your tool belt. Without it, you won't be able to manage all of the stuff you need.");

                        }
                    }
                    else
                    {
                        if (item.Name == Names.HintList && CollectionsHandler.VerifyInventory(Names.HintList))
                        {
                            DialogueHandler.PrintLine("You already have all of the help I can give you. If you forget the commands, use HELP. If you just wanted one hint, just type HINT. No need for USE or CHECK.");
                        }
                        else
                        {
                            item.GetItem();
                            CollectionsHandler.AddInventory(item);
                            currentLocation.GetItems.Remove(item.Name);
                        }
                    }
                }
                else if (CollectionsHandler.VerifyInventory(item.Name))
                {
                    DialogueHandler.PrintLine($"You already have {(item.Name.EndsWith('s') ? "" : "a ")}{item.Name}.");
                }
                else if (GameState.Current.CurrentLocation.Locked)
                {
                    if(GameState.Current.CurrentLocation.Name == Names.Basement)
                    {
                        DialogueHandler.PrintLine("It's too dark to see anything. You need to find a light source.");
                    }
                    else
                    {
                        DialogueHandler.PrintLine("You need to get in the room first.");
                    } 
                }
                else
                {
                    DialogueHandler.PrintLine($"The {currentLocation.Name.ToLower()} doesn't have {(item.Name.EndsWith('s') ? "any" : "a")} {item.Name}.");
                }
            }
            else
            {
                target = HandleBedAndSink(target);                
                Interactable interactable = CollectionsHandler.VerifyInteractable(target);
                if (interactable != null)
                {
                    string message = interactable.Name switch
                    {
                        Names.Towel => "It's sweaty and gross. Just leave it here to dry.",
                        Names.Candles => "You think about grabbing them, but then you'd have to reset them, and, if you burn one, they'll be uneven. It's just not worth it.",
                        Names.Chair => "There's weirdly no strap on your tool belt for the chair. You can fit some wild items on your belt so this must mean that you don't need it for the plan.",
                        Names.HomeGym => "If you take it out of here, it will just sit around wherever you move it to until you eventually bring it back. Best to just leave it.",
                        Names.Sander => "It's been through enough taking out the bishop. It doesn't seem like it would do much more from here anyway.",
                        Names.Chest => "You can't even open it yet. Best to just leave it be.",
                        _ => $"You can't take the {interactable.Name} with you."
                    };
                    DialogueHandler.PrintLine(message);
                }
                else
                {
                    DialogueHandler.PrintLine($"The {currentLocation.Name.ToLower()} doesn't have {(target.EndsWith('s') ? "any" : "a")} {target.ToLower()}.");
                }
            }
        }

        private static string HandleBedAndSink(string target)
        {
            if (target == "bed")
                {
                    target = GameState.Current.CurrentLocation.Name.ToLower().Split(" ")[0] + " " + target;
                }
                if (target == Names.Sink)
                {
                    target = GameState.Current.CurrentLocation.Name.ToLower() + " " + target;
                }
            return target;
        }
    }
}
