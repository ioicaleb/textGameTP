using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Rooms
{
    public class GuestBedroom : Room
    {
        public GuestBedroom() : base()
        {
            Name = Names.GuestBedroom;
            EncounterChance = 0.45;
            Description = "The guest bedroom is still messy from a recent guest. You really need to get around to cleaning the room up. The BED is untidy and the NIGHTSTAND is disheveled.";
            GetItems = [Names.Guard];
            Interactables = [Names.LightSwitch, Names.GuestBed, Names.Nightstand];
            Image = @"                                                                                     
              ||@@@                                                            
              ||@@@@  
              ||,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,||    
              ||,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,||     
              ||,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,||    
              ||........................................................||     
              ||                                                        ||";
        }
    }
}
