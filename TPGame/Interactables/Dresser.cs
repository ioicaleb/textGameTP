using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Interactables
{
    public class Dresser : Interactable
    {
        public Dresser()
        {
            Name = Names.Dresser;
            Description = "A long mahogany dresser with a mirror on top. You check each drawer but only find neatly folded clothes.\n" +
                "You've been on top of your laundry lately, a refreshing change of pace. There's nothing of real use here.";
        }
    }
}
