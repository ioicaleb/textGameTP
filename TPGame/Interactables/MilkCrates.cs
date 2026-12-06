using TPGame.Commands;
using TPGame.Handlers;
using TPGame.Models;

namespace TPGame.Interactables
{
    public class MilkCrates : Interactable
    {
        public MilkCrates() 
        {
            Name = "milk crates";
            Description = "Plastic crates that were left here by the previous owner. You constantly debate back and forth about getting rid of them but worry they might be useful one day.";
        }

        /// <summary>
        /// Drops boss health to 0
        /// Player must still lick boss to defeat it
        /// </summary>
        public override void UseInteractable()
        {
            if (InputHandler.Character.Lollipop.Name == "Rook" && InputHandler.Character.Lollipop.Health > 0)
            {
                InputHandler.Character.AttackBoss("You grab one of the milk crates and vault from one to a stack of two and leap toward the rook. With a thunderous force, you smash into its thick candy shell, thinning it significantly.");
            }
            else
            {
                base.UseInteractable("The milk crates don't seem to have much use right now.");
            }
        }
    }
}
