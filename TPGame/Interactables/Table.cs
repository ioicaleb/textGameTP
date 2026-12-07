using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Interactables
{
    public class Table : Interactable
    {
        public Table() 
        {
            Name = Names.Table;
            Description = "A long wooden table with candles and clean plates. You left it set mostly for show as you more often than not eat off the coffee table and couch.";
        }
    }
}
