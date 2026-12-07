using TPGame.Models;
using TPGame.Items;
using TPGame.Handlers;
using TPGame.Dictionaries;
using TPGame.Rooms;

namespace TPGame.Interactables
{
    public class WaterBowl : Interactable
    {
        public WaterBowl()
        {
            Name = Names.WaterBowl;
            Description = "A small bowl with \"Domino\" across the front. The water dish glistens with fresh water. You don't have any pets which gives you pause, but that seems like an issue for another time.";
        }

        private int WaterLevel = 50;

        public bool Used() => WaterLevel < 50;

        public override void UseInteractable()
        {
            string message;
            if (CollectionsHandler.VerifyInventory(Names.WaterBottle) && !Used())
            {
                ((WaterBottle)CollectionsHandler.CheckInventory(Names.WaterBottle)).AddWater(WaterLevel);
                ((Kitchen)CollectionsHandler.CheckRoom(Names.Kitchen)).WaterUsed = true;
                WaterLevel = 0;
                DialogueHandler.PrintLine("You kneel down and inspect the water briefly. Desperate times...");
                DialogueHandler.AddPause(300);
                message = "You gently pour as much of the water as you can into your water bottle.";
            }
            else
            {
                message = "The bowl seems to be in pristine condition. Where did it come from? How did it get filled with water? You move on without thinking too hard about it.";
            }
            base.UseInteractable(message);
        }
    }
}
