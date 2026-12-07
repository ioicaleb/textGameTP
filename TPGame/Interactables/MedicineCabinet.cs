using TPGame.Dictionaries;
using TPGame.Models;
using TPGame.Handlers;

namespace TPGame.Interactables
{
    public class MedicineCabinet : Interactable
    {
        public MedicineCabinet() 
        {
            Name = Names.MedicineCabinet;
            Description = "The mirror stands out from the wall. Behind it is your medicine cabinet, which may hold something of use.";
        }

        public override void UseInteractable()
        {
            base.UseInteractable("Behind the mirror are three shelves. Most of what's on them is not helpful" + (CollectionsHandler.VerifyInventory(Names.Dentures) ? "" : ", except for the DENTURES. You might be able to do some damage with them") + ".");
        }
    }
}
