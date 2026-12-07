using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Interactables
{
    public class Candles : Interactable
    {
        public Candles()
        {
            Name = Names.Candles;
            Description = "A set of tall candles that line the dining room table. They're in pristine condition as you've never lit them.\n" +
                "You always intended to use them for a romantic or meaningful dinner but never think to light them when the occasion seems right.";
        }
    }
}
