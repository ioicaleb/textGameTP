using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Interactables
{
    public class Towel : Interactable
    {
        public Towel()
        {
            Name = Names.Towel;
            Description = "A solid blue towel that has slightly faded from being washed too many times. You still remember the day you bought it. Though its color is fading, the feel still can't be beat.";
        }

        private bool Used = false;

        public override void UseInteractable()
        {
            string message;
            if (!Used)
            {
                message = "You use the towel to wipe off your accumulated sweat. It's been rough going and taking a break to towel off has reinvigorated you.";
                Used = true;
                Description += " The towel is slightly damp from your sweat.";
            }
            else
            {
                message = "The towel is still damp and smells slightly. Probably best to not use it until you can wash it.";
            }
            base.UseInteractable(message);
        }
    }
}
