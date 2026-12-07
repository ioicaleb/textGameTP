using System;
using TPGame.Models;
using TPGame.Dictionaries;

namespace TPGame.Interactables
{
    public class LightSwitch : Interactable
    {
        public LightSwitch() 
        {
            Name = Names.LightSwitch;
            Description = "While the light may be fine enough for you to see, you can always adjust the text and background to help see better.";
        }

        private bool On = true;

        public override void UseInteractable()
        {
            if (On)
            {
                GameState.IO.SetTheme(IO.Theme.Dark);
                GameState.IO.Clear();
                On = false;
            }
            else
            {
                GameState.IO.SetTheme(IO.Theme.Light);
                GameState.IO.Clear();
                On = true;
            }
            base.UseInteractable($"*Click* You flick the lights " + (On ? "on" : "off") + ".");
        }
    }
}
