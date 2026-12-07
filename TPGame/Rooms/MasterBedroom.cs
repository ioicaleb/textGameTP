using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Rooms
{
    public class MasterBedroom : Room
    {
        public MasterBedroom() : base()
        {
            Name = Names.MasterBedroom;
            EncounterChance = 0.6;
            Description = "You return to the Master Bedroom. Perhaps, you missed something before. Better safe than sorry. Couldn't hurt to check under the BED, through the DRESSER, or in the CLOSET.";
            GetItems = [Names.ToolBelt];
            Interactables = [Names.LightSwitch, Names.MasterBed, Names.Dresser, Names.Closet];
            Image = @"
    |))
    |))
    |))
    |))                                                                                             
    |)) #######                                                                                      
    |))##########                                                                              ((| 
    |)),,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,((|  
    |)),,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,((|  
    |)),,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,((|  
    |)),,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,((|  
    |)),,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,((| 
    |))////////////////////////////////////////////////////////////////////////////////////////((|  
    |))////////////////////////////////////////////////////////////////////////////////////////((|  
    |))                                                                                        ((|                                      
    |))                                                                                        ((|";
        }
    }
}
