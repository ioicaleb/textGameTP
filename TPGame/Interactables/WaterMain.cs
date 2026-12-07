using TPGame.Dictionaries;
using TPGame.Models;
using TPGame.Handlers;

namespace TPGame.Interactables
{
    public class WaterMain : Interactable
    {
        public WaterMain() 
        {
            Name = Names.WaterMain;
        }

        public override string Description => "A pipe with a bright yellow handle that controls the flow of water to the entire house. It's currently " + (On ? "on":"off") + ".";

        public bool On = false;

        /// <summary>
        /// Adds water to both sinks
        /// </summary>
        public override void UseInteractable()
        {
            string message;
            if (!On)
            {
                On = true;
                message = "You turn the handle, which results in the pipes gently rumbling. You can hear a short burst of water running through the pipes.\n" +
                    "The pipes quickly go quiet. It seems there wasn't much water left.";
                ((Sink)CollectionsHandler.VerifyInteractable(Names.KitchenSink)).WaterLevel += 50;
                ((Sink)CollectionsHandler.VerifyInteractable(Names.BathroomSink)).WaterLevel += 50;
            }
            else 
            {
                message = "Turning the handle off and on doesn't seem to be having any further effect.";
            }
            base.UseInteractable(message);
        }
    }
}
