using TPGame.Handlers;
using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Rooms
{
    public class Garage : Room
    {
        public Garage() : base()
        {
            Name = Names.Garage;
            Description = "You turn the knob to discover that the door is locked. No matter how hard you press against the door, while trying to not break it down (you still have to live here after all), you can't seem to get in. You need to find the KEY.";
            Image = "";
            Locked = true;
            AddUsableItem();
        }

        private void AddUsableItem()
        {
            UsableItems.Add(Names.Key);
        }


        public override void Unlock()
        {
            Locked = false;
            Description = "The door to the garage sticks slightly as you force it open. You pull the string on the light bulb to see a messy, disorganized garage.\nYou almost trip over your belt SANDER, whose cord runs into the wall plug near the door.";
            Interactables = [Names.LightSwitch, Names.Sander];
            Image = @"
                               &&&&&&&&&&&&&&&&&&&&&&&&&&&&&\                                       
                          &&&&&&&###########&&&##############\                                      
               &&&&&&&&&&&&&&&&&&###########&&&###############\                                     
         &&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&            
        &&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&(((&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&         
       &&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&#&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&))       
       &&&&&&&&&&&&&& (((()))) &&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&& (((()))) &&&&&&&&&&))       
       &&&&&&&&&&&&& ((      )) &&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&& ((      )) &&&&&&&&&&&      
       &&&&&&&&&&&& ((        )) &&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&& ((        )) &&&&&&&&&&      
       ____________  ((      ))  _____________________________________  ((      ))  __________      
                      (((())))                                           (((())))";

            InputHandler.EnterRoom(Name);
        }

        public override void DefeatBoss() 
        {
            string message = "As you look around, you can see your CAR parked where you left it and a CRAFT BENCH set up against the far wall.";
            Description = Description.Split("\n")[0] + "\n" + message;
            DialogueHandler.PrintLine(message);
            Interactables.Add(Names.CraftBench);
            Interactables.Add(Names.Car);
            UsableItems.Add(Names.Knife);
            BossDefeated = true;
        }

        public override bool RollEncounter() => !Locked && !BossDefeated;
    }
}
