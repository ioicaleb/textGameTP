using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Rooms
{
    public class Office : Room
    {
        public Office() : base()
        {
            Name = Names.Office;
            EncounterChance = 0.4;
            Description = "Small but cozy, you always feel at peace in your office. Your COMPUTER sits on a mahogany DESK.";
            GetItems = [Names.Batteries, Names.HintList];
            Interactables = [Names.LightSwitch, Names.Desk, Names.Computer];
            Image = @"                                          
                                 ----------------------                                                   
                                 |####################|                                                   
                                 |####################|                                                   
                                 |####################|                                                   
                                 |####################|                                            
                                 |____________________|                               
                                      ***||||***                              
                                   ****//||||\\****                                 
      -------------------------------------------------------------------------------               
      |&&&&&&&&&&&&&&&&&&&&&,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,&&&&&&&&&&&&&&&&&&&&&&&&&&|                      
      |&&&&&&&&&&&&&&&&&&&&&&&,,,,,,,,,,,,,,,,,,,,,,,,,,&&&&&&&&&&&&&&&&&&&&&&&&&&&&|                      
      |_____________________________________________________________________________|                    
            @|||@                                                        @|||@                      
            @|||@                                                        @|||@                                     
            @|||@                                                        @|||@                             
            @|||@                                                        @|||@                             
            @|||@                                                        @|||@                            
            @|||@                                                        @|||@                            
            @|||@                                                        @|||@";
        }
    }
}
