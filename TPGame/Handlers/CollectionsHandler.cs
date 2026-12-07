using System.Collections.Generic;
using TPGame.Rooms;
using TPGame.Models;
using TPGame.Dictionaries;
using System;
using System.Linq;

namespace TPGame.Handlers
{
    public static class CollectionsHandler
    {

        public readonly static Dictionary<string, string> ValidInputs = new()
        {
            ["Move"] = "(Room) All done in this room? Move on to the next room, but watch out for potential tootsie pops.",
            ["Lick"] = "The only way to get to the center is to erode the candy coating. Get licking!",
            ["Sugar"] = "Strategy, eh? Well if you're worried about taking that next lick, confirm your sugar level before going for it.",
            ["Map"] = "This house is so big that it's easy to get lost in. Pull out the map to see where to go next.",
            ["Search"] = "You may have missed something you can interact with. Take another look around.",
            ["Check"] = "(Item) You remember that thing you picked up earlier? It might be useful. Check it out just to be sure.",
            ["Use"] = "(Item) Those items in your pack aren't just there to look pretty. Put them to good use",
            ["Get"] = "(Item) Your supplies have been scattered. You must recover them. If you come across one, use this to add it to your tool belt.",
            ["Hint"] = "In the stress and surprise, you may have forgotten your master plan. That's fine. You can scan your mind for bits of the plan.",
            ["Help"] = "It helps to take time to reflect on your options. Help yourself out by stopping for a breather.",
            ["Quit"] = "There are no saves, but you can quit out whenever you feel like it."
        };

        public static Item VerifyItem(string itemName) => Array.Find(GameState.Current.AllItems, i => i.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));

        public static Item CheckInventory(string itemName)
        {
            Item item = VerifyItem(itemName);
            if (GameState.Current.Inventory.Any(i => i == item))
            {
                return item;
            }
            return null;
        }

        public static Room CheckRoom(string roomName)
        {
            Room room = GameState.Current.Rooms.Find(r => r.Name.Equals(roomName, StringComparison.OrdinalIgnoreCase));
            return room;
        }

        public static Interactable VerifyInteractable(string interactableName) => Array.Find(GameState.Current.AllInteractables, i => i.Name.Equals(interactableName, StringComparison.OrdinalIgnoreCase));

        public static bool VerifyRoom(string roomName) => CheckRoom(roomName) != null;
        public static bool VerifyInventory(string itemName) => CheckInventory(itemName) != null;

        public static void HideUsedItem(string itemName) => CheckInventory(itemName).Hide = true;

        public static void AddInventory(Item item) => GameState.Current.Inventory.Add(item);

        public static void AddHiddenRoom() => GameState.Current.Rooms.Add(new HiddenRoom());

        public static void ListInputs()
        {
            foreach (KeyValuePair<string, string> i in ValidInputs)
            {
                DialogueHandler.PrintLine($"{i.Key} - {i.Value}");
            }
        }

        public static void ListRooms()
        {
            foreach (Room room in GameState.Current.Rooms)
            {
                string roomName = room.Name;
                if (room.Locked)
                {
                    
                    if(room.Name == Names.Basement)
                    {
                        roomName += " (Dark)";
                    }
                    else
                    {
                        roomName += " (Locked)";
                    }
                }
                if (room.Name == GameState.Current.CurrentLocation.Name)
                {
                    roomName += " - Current Location";
                }
                DialogueHandler.PrintLine($"{roomName}");
            }
        }

        public static void ListInventory()
        {
            if (GameState.Current.Inventory.Count > 1)
            {
                foreach (Item i in GameState.Current.Inventory)
                {
                    if (!i.Hide && i.Name != Names.ToolBelt)
                    {
                        DialogueHandler.PrintLine($"-{char.ToUpper(i.Name[0])}{i.Name.Substring(1)}");
                    }
                }
            }
            else
            {
                DialogueHandler.PrintLine("");
            }
        }
    }
}
