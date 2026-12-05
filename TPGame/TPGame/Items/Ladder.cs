using TPGame.Handlers;
using TPGame.Models;
using TPGame.Rooms;
using TPGame.Dictionaries;

namespace TPGame.Items
{
    public class Ladder : Item
    {
        public Ladder()
        {
            Name = "ladder";
            Description = "The lollipop sticks surprisingly support your weight without any sign of breaking. You even fashioned convenient places to put your hands.";
        }

        public override void UseItem()
        {
            Attic attic = (Attic)Collections.VerifyRoom("Attic");
            if (attic.Locked)
            {
                base.UseItem("You hook the ends of the ladder into the slots on the attic hatch. After a quick integrity check, you confidently climb into the attic.");
                Collections.HideUsedItem(Name);
                attic.Unlock();
            }
            else 
            {
                base.UseItem("As impressed as you are by your craftsmanship, you decide not to tempt fate and leave the ladder in place.");
            }
        }

        public override void GetItem()
        {
            base.GetItem("You assemble the ladder and lift it proudly. Strangely, there is a spot on your tool belt to secure the ladder. Convenient.");
            InputHandler.Character.Player.RemoveSticks();
        }
    }
}
