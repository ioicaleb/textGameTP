using TPGame.Models;
using TPGame.Handlers;
using TPGame.Dictionaries;
using TPGame.Commands;

namespace TPGame.Interactables
{
    public class Sander : Interactable
    {
        public Sander() 
        {
            Name = Names.Sander;
            Description = "A belt sander that looks like it could do some real damage. If the cord wasn't so short, you might be able to really put the hurt on some lollipops.";
        }

        public override void UseInteractable()
        {
            if (GameState.Current.Lollipop.Name == Names.Bishop && GameState.Current.Lollipop.Health > 0)
            {
                CharacterCommand.AttackBoss("You grab the sander and grind the bishop down to a thin shell. One more lick ought to reach the core.");
            }
            else
            {
                base.UseInteractable("The sander doesn't seem to have much use right now.");
            }
        }
    }
}
