using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Rooms
{
    public class Bathroom : Room
    {
        public Bathroom() : base()
        {
            Name = Names.Bathroom;
            EncounterChance = 0.2;
            Description = "You enter the bathroom, looking to take a break from your lollipop fighting. The modestly sized room fits a SINK with a mirrored MEDICINE CABINET above it, a BATHTUB with your favorite TOWEL hanging on a nearby towel rack, and a porcelain white TOILET.";
            GetItems = [Names.Dentures];
            Interactables = [Names.LightSwitch, Names.BathroomSink, Names.Bathtub, Names.Towel, Names.MedicineCabinet, Names.Toilet];
            Image = @" 
            __________                    
            |________|,                 
            |        |   /              
            |        |  /              
            |        / /               
            |       / /__________       
            |      /__|_________|_      
             \                   /      
              \                 /       
               |               /        
               |              /         
               |              |         
               |______________|";
        }
    }
}
