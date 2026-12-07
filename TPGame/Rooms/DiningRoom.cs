using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Rooms
{
    public class DiningRoom : Room
    {
        public DiningRoom() : base()
        {
            Name = Names.DiningRoom;
            EncounterChance = 0.7;
            Description = "The dining room is ornately decorated. The TABLE is set with silver candle holders with long white CANDLES and empty dishes. The CHAIRs are all pushed in courteously.";
            Interactables = [Names.LightSwitch, Names.Candles, Names.Chair, Names.Table];
            Image = @"
   \\                             /           /       /                               //  
    \\                            #           #       #                              //   
     \\  _________________________#___________#_______#__________________________  //    
      \\______________               |               |               ______________//     
       _______________)             /                 \             (_______________      
        ||          ||             /                   \             ||          ||       
        ||          ||             |                   |             ||          ||
        ||          ||             |                   |             ||          ||
        ||          ||              \                 /              ||          ||
        ||          ||                ________________               ||          ||";
        }
    }
}
