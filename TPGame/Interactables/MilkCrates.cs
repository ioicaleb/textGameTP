using TPGame.Handlers;
using TPGame.Models;
using TPGame.Dictionaries;
using TPGame.Commands;

namespace TPGame.Interactables
{
    public class MilkCrates : Interactable
    {
        public MilkCrates() 
        {
            Name = Names.MilkCrates;
            Description = "Plastic crates that were left here by the previous owner. You constantly debate back and forth about getting rid of them but worry they might be useful one day.";
        }

        /// <summary>
        /// Drops boss health to 0
        /// Player must still lick boss to defeat it
        /// </summary>
        public override void UseInteractable()
        {
            if (GameState.Current.Lollipop.Name == Names.Rook && GameState.Current.Lollipop.Health > 0)
            {
                CharacterCommand.AttackBoss("You grab one of the milk crates and vault from one to a stack of two and leap toward the rook. With a thunderous force, you smash into its thick candy shell, thinning it significantly.");
            }
            else
            {
                base.UseInteractable("The milk crates don't seem to have much use right now.");
            }
        }
    }
}
