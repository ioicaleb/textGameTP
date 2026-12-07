using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Rooms
{
    public class Kitchen : Room
    {
        public bool WaterUsed = false;
        public bool KnifeTaken = false;
        public override string Description => "The kitchen seems disturbingly still. Your FRIDGE is silent, the SINK is dry as a bone, the CABINET doors are shut tight, and the WATER BOWL" + (WaterUsed ? " sits dry as a bone" : " is full and still") + ". Everything seems to be neatly in its place." + (KnifeTaken ? "" : "\nExcept for your utility KNIFE, which you seem to have left on the counter near the sink.");

        public Kitchen() : base()
        {
            Name = Names.Kitchen;
            EncounterChance = 0.8;
            GetItems = [Names.Knife, Names.WaterBottle];
            Interactables = [Names.LightSwitch, Names.KitchenSink, Names.Cabinet, Names.Fridge, Names.WaterBowl];
            Image = @"
                                         /------------\                                           
                                        /**************\                                          
                                        |**/--------\***|                                         
                                        |**|        |***|                                        
                                        |**|        |***|                                        
                                        |**|                                                       
                                        |**|                                                       
                                        |**|                                                       
                              (____     |**|     ____)                                             
                                 ||     |**|     ||                                                
                                 ||     |**|     ||                                             
           ____________________________________________________________                          
            \%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%/                           
            |########################################################|                           
            |########################################################|                           
            |________________________________________________________|
";
        }
    }
}
