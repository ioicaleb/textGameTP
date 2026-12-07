using TPGame.Handlers;
using TPGame.Rooms;
using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Items
{
    public class MetalDetector : Item
    {
        public MetalDetector()
        {
            Name = Names.MetalDetector;
            Description = "A relatively small, relatively weak metal detector that should be plenty to find what you might need.";
        }

        public override void GetItem()
        {
            Basement basement = (Basement)CollectionsHandler.CheckRoom(Names.Basement);
            basement.Description = basement.Description.Split("\n")[0];
            base.GetItem("You slip the metal detector over your back and through the strap tying it to your back.");
        }

        public override void UseItem()
        {
            string message;
            if (!((Backyard)CollectionsHandler.CheckRoom(Names.Backyard)).UsableItems.Contains(Names.Shovel))
            {
                ((Backyard)CollectionsHandler.CheckRoom(Names.Backyard)).UsableItems.Add(Names.Shovel);
                DialogueHandler.PrintLine("You scan pile after pile, in search of something you hope is there. Your resolve weakens as you wonder if there is anything to find. What are the odds of it being metal?\n*BEEP BEEP*");
                DialogueHandler.AddPause(300);
                message = "Very good, apparently. You note the spot.";
                CollectionsHandler.HideUsedItem(Name);
            }
            else
            {
                message = "You pat the metal detector for a job well done.";
            }
            base.UseItem(message);
        }
    }
}
