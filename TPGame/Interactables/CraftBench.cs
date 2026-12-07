using TPGame.Handlers;
using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Interactables
{
    public class CraftBench : Interactable
    {
        public CraftBench()
        {
            Name = Names.CraftBench;
            Description = "A sturdy workbench that has almost enough tools to make whatever you need,\nmeaning that whatever you need, you always have almost enough tools to make it.";
        }

        public override void UseInteractable()
        {
            base.UseInteractable("You scan the bench for ideas of what to make.");

            if (CollectionsHandler.VerifyInventory(Names.Ladder))
            {
                DialogueHandler.PrintLine("Nothing comes to mind based on what's scattered across the bench.");
            }
            else
            {
                if (GameState.Current.Player.GetSticks() < 10)
                {
                    DialogueHandler.PrintLine("You can build a LADDER to reach the ATTIC. Except, you don't seem to have anything you could use to build it with...");
                    DialogueHandler.AddPause(200);
                    DialogueHandler.PrintLine("The LOLLIPOP STICKS! They would be perfect! You need at least 10 though. That means you need " + (10 - GameState.Current.Player.GetSticks()) + " more sticks.");
                }
                else
                {
                    DialogueHandler.PrintLine("You can build a LADDER to reach the ATTIC. You believe that the lollipop sticks can handle your weight with some modifications.");
                    if (CollectionsHandler.VerifyInventory(Names.Knife))
                    {
                        DialogueHandler.PrintLine("Luckily, you have your utility KNIFE that you can USE to modify the sticks.");
                    }
                    else
                    {
                        DialogueHandler.PrintLine("Unfortunately, your bench is missing something to cut the sticks");
                    }
                }
            }

        }
    }
}
