using TPGame.Dictionaries;
using TPGame.Handlers;
using TPGame.Items;
using TPGame.Models;

namespace TPGame.Interactables
{
    public class Sink : Interactable
    {
        public Sink(string roomName)
        {
            Name = Names.Sink;
            
            switch (roomName)
            {
                case Names.Bathroom:
                    Name = Names.BathroomSink;
                    Description = "A small sink with a mirror above it. Your toothbrush sits in a cup next to a mostly empty tube of toothpaste.";
                    break;
                case Names.Kitchen:
                    Name = Names.KitchenSink;
                    Description = "A single-chambered metal sink that is currently empty. You cleaned all of your dishes the night before.";
                    break;
                default:
                    Name = Names.Sink;
                    Description = "A sink.";
                    break;
            }
        }

        public int WaterLevel = 0;

        public override void UseInteractable()
        {
            string message;
            if (CollectionsHandler.VerifyInventory(Names.WaterBottle) && WaterLevel > 0)
            {
                ((WaterBottle)CollectionsHandler.CheckInventory(Names.WaterBottle)).AddWater(WaterLevel);
                WaterLevel = 0;
                message = "You're able to get a little bit of water out of the sink.";
            }
            else if (WaterLevel == 0)
            {
                message = "No matter how hard you try, you can't get any water out of the sink.";
            }
            else
            {
                DialogueHandler.PrintLine("Having solved the lack of water, you move on to figuring out how to solve the logistical problem of having nowhere to put it. Drinking straight from the tap doesn't seem feasible as the water will run out before you even get your head under. Your hands are disgusting at this point, and washing them feels counterproductive.");
                DialogueHandler.AddPause(300);
                message = "That's when you realize that you haven't brushed your teeth yet. This should make for a nice pay day for your dentist.";
            }
            base.UseInteractable(message);
        }
    }
}
