using TPGame.Handlers;
using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Items
{
    public class Dentures : Item
    {
        public Dentures()
        {
            Name = Names.Dentures;
            Description = "A set of false teeth that look weak but may be able to give you a little more bite. You can bite more aggressively with these on.";
        }

        public override void GetItem()
        {
            GameState.Current.Player.SetCrit(0.85);
            string message = "You grab the false teeth. Are they dentures? What's the difference? ";
            if (CollectionsHandler.VerifyInventory(Names.Guard))
            {
                message += "\nYou pop out your mouth guard while considering that maybe there isn't a difference. Maybe it has to do with what they're made of?\n";
            }
            message += "You're so distracted that you put them over your teeth without thinking about the fact that you don't own any false teeth. Too late now.";
            base.GetItem(message);
        }

        public override void UseItem()
        {
            base.UseItem("You pick at the false teeth. You don't know whose these were, and you hope they've been cleaned at some point...");
        }
    }
}
