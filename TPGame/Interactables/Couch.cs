using TPGame.Dictionaries;
using TPGame.Models;
using TPGame.Handlers;

namespace TPGame.Interactables
{
    public class Couch : Interactable
    {
        public Couch()
        {
            Name = Names.Couch;
            Description = "A comfortable couch that is a lovely forest green color. The couch remains the centerpiece of your living room design aesthetic, " +
                "but more importantly, the cushions pull out. A good cleaning seems to be in order.";
        }

        public override void UseInteractable()
        {
            string message = "You rummage through the couch cushions, pushing aside clumps of dust and indistinguishable crumbs.";
            if (!CollectionsHandler.VerifyInventory(Names.Key))
            {
                message += " Your hands brush against something metallic. You see a small silver KEY with a green rubber top, meaning this is the KEY to the GARAGE.";
            }
            if (!CollectionsHandler.VerifyInventory(Names.Mints))
            {
                message += " Some small white candies roll out from behind a cushion. Even from here, you can smell that these are MINTS. Might come in handy, somehow.";
            }
            base.UseInteractable(message);
        }
    }
}
