using TPGame.Handlers;
using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Rooms
{
    public class HiddenRoom : Room
    {
        public HiddenRoom() : base()
        { 
            Name= Names.HiddenRoom;
            Description = "The spiral staircase stretches on and on, down deeper and deeper below your house. Your feet finally find a landing on a solid concrete floor. A bright light blinds you before your eyes can adjust.";
            Interactables = [Names.LightSwitch];
            AddUsableItem();
        }

        private void AddUsableItem()
        {
            UsableItems.Add(Names.Knife);
            UsableItems.Add(Names.Shovel);
        }

        public override bool RollEncounter() => !BossDefeated;

        public override void DefeatBoss()
        {
            Interactables.Add(Names.EndGame);
            BossDefeated = true;
            string message = "\nYou see a BUTTON on the far wall with a sign over it that says, \n\"Evil Plan Abort Button\nDo Not Press Unless King Has Been Defeated\".";
            Description += message;
            DialogueHandler.PrintLine(message);
        }
    }
}
