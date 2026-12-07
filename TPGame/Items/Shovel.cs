using TPGame.Handlers;
using TPGame.Interactables;
using TPGame.Models;
using TPGame.Rooms;
using TPGame.Dictionaries;
using TPGame.Commands;

namespace TPGame.Items
{
    public class Shovel : Item
    {
        public Shovel()
        {
            Name = Names.Shovel;
            Description = "A metal shovel with a wooden shaft and a comfortable plastic grip. You haven't used it much since you planted your garden.";
        }

        public override void UseItem()
        {
            string message;
            if (!((Backyard)CollectionsHandler.CheckRoom(Names.Backyard)).Interactables.Contains(Names.BuriedSwitch))
            {
                ((Backyard)CollectionsHandler.CheckRoom(Names.Backyard)).Interactables.Add(Names.BuriedSwitch);
                ((BuriedSwitch)CollectionsHandler.VerifyInteractable(Names.BuriedSwitch)).Hidden = false;
                message = "You scoop up the loose dirt with ease. It's not long before you uncover a strange metal plate with a SWITCH covered in a plastic case.";
            }
            else if (GameState.Current.CurrentLocation.Name == Names.HiddenRoom)
            {
                message = "You unstrap your trusty shovel. With a barbaric shout, you wallop the king, bashing layer after layer from its shell. You smash until the wooden handle on your shovel cracks and splinters in two. " + CharacterCommand.AttackKing(25);
                CollectionsHandler.HideUsedItem(Name);
            }
            else
            {
                message = "You think that you could get a good swing out of this, if necessary. You're not sure how the handle will withstand an attack.";
            }
            base.UseItem(message);
        }
    }
}
