using TPGame.Handlers;
using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Rooms
{
    public class Basement : Room
    {
        public Basement() : base()
        {
            Name = Names.Basement;
            Description = "You open the door to the basement and creep down the steps.\nThe basement is pitch black. You can't see your own hands.\nThe light switch clicks uselessly." +
                          "\n...\nYou need to find a light source to explore further.";
            UsableItems.Add(Names.CampingLantern);
            Locked = true;
            Image = @"









";
        }

        public override bool RollEncounter() => !Locked && !BossDefeated;

        public void Light() 
        {
            Image = @"
                                      |||||              |   |        
                                      |||||              |   |                             
                                      |||||              |   |                             
                              .....................______|   |         
                              |                   |          |            
                              |   ______________  |__________|
                              |   |            |  |                      
                              |   |            |  |
                              |   |            |  |                      
                              |   |____________|  |
                              |                   |                      
                              |                   |
                              |                   |                      
                              |                   |
                              .....................
";
            Locked = false;
            string message = "In the dim light of the basement, you can see a stack of MILK CRATES and a vague silhouette.";
            Description = Description.Split("\n")[0] + "\n" + message;
            Interactables.Add(Names.MilkCrates);
            InputHandler.EnterRoom(Name);
        }

        public override void DefeatBoss()
        {
            GetItems.Add(Names.MetalDetector);
            GetItems.Add(Names.Shovel);
            Interactables.Add(Names.Furnace);
            Interactables.Add(Names.WaterMain);
            BossDefeated = true;
            string message = "The pale glow of the lantern illuminates the FURNACE and the WATER MAIN.\n On a wall rack, you see your METAL DETECTOR and SHOVEL.";
            DialogueHandler.PrintLine(message);
            Description = Description.Split("\n")[0] + message;
        }
    }
}
