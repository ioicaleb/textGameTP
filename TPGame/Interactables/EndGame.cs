using System;
using TPGame.Handlers;
using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Interactables
{
    public class EndGame : Interactable
    {
        public EndGame()
        {
            Name = Names.EndGame;
            Description = "A mysterious button that seems to be the only thing in the room. It's glowing softly. A sign above says \"Win Game.\"";
        }

        /// <summary>
        /// Ends game in victory
        /// </summary>
        public override void UseInteractable()
        {
            base.UseInteractable("You approach the button reverently. The solution to all of your problems lay before you. Do you trust the sign? Is this a trap?\nYou push the button enthusiastically.");
            DialogueHandler.AddPause(800);
            IO.Theme active = GameState.IO.GetActiveTheme();
            GameState.IO.SetTheme(active == IO.Theme.Dark ? IO.Theme.Light : IO.Theme.Dark);
            GameState.IO.Clear();
            DialogueHandler.AddPause(750);
            DialogueHandler.PrintLine("Everything goes "  + (active == IO.Theme.Dark ? "white" : "dark") + " for a few seconds.");
            DialogueHandler.AddPause(750);
            GameState.IO.SetTheme(active);
            GameState.IO.Clear();
            DialogueHandler.PrintLine("When it fades, you see that you are back in your yard. The dirt piles are gone. Your tool belt is gone. All of the items you collected are gone.");
            DialogueHandler.AddPause(500);
            DialogueHandler.PrintLine("It's over. Great job!", 40);
            CommandHandler.WinGame();
        }
    }
}
