using TPGame.Handlers;
using TPGame.Commands;
using TPGame;

namespace Tests
{
    [TestClass]
    [DoNotParallelize]
    public class FullGameTest
    {
        [TestMethod]
        public void TestFullGame()
        {
            //Arrange
            GameState.NewGame();
            DialogueHandler.SkipDelays = true;

            //Act
            PlayGameForMe();
            
            //Assert
            Assert.IsTrue(GameState.Current.GameOver);
        }
    
        public static void PlayGameForMe()
        {
            InputHandler.CreateSendAction(["use", "light switch"]);
            InputHandler.CreateSendAction(["get", "tool belt"]);
            InputHandler.CreateSendAction(["move", "kitchen"]);
            InputHandler.CreateSendAction(["get", "knife"]);
            InputHandler.CreateSendAction(["get", "water bottle"]);
            InputHandler.CreateSendAction(["use", "water bowl"]);
            InputHandler.CreateSendAction(["use", "water bottle"]);
            GameState.Current.InCombat = false;
            InputHandler.CreateSendAction(["move", "living room"]);
            InputHandler.CreateSendAction(["get", "mints"]);
            InputHandler.CreateSendAction(["get", "key"]);
            GameState.Current.InCombat = false;
            InputHandler.CreateSendAction(["move", "guest bedroom"]);
            InputHandler.CreateSendAction(["get", "guard"]);
            GameState.Current.InCombat = false;
            InputHandler.CreateSendAction(["move", "bathroom"]);
            InputHandler.CreateSendAction(["get", "dentures"]);
            InputHandler.CreateSendAction(["use", "toilet"]);
            InputHandler.CreateSendAction(["use", "water bottle"]);
            GameState.Current.InCombat = false;
            InputHandler.CreateSendAction(["move", "office"]);
            InputHandler.CreateSendAction(["get", "batteries"]);
            GameState.Current.InCombat = false;
            GrindXP();
            InputHandler.CreateSendAction(["move", "garage"]);
            InputHandler.CreateSendAction(["use", "key"]);
            InputHandler.CreateSendAction(["use", "sander"]);
            while (!GameState.Current.CurrentLocation.BossDefeated && GameState.Current.Player.GetSugar() < 100)
            {
                InputHandler.CreateSendAction(["lick"]);
            }
            InputHandler.CreateSendAction(["use", "knife"]);
            InputHandler.CreateSendAction(["get", "ladder"]);
            InputHandler.CreateSendAction(["move", "attic"]);
            InputHandler.CreateSendAction(["use", "ladder"]);
            InputHandler.CreateSendAction(["use", "home gym"]);
            while (!GameState.Current.CurrentLocation.BossDefeated && GameState.Current.Player.GetSugar() < 100)
            {
                InputHandler.CreateSendAction(["lick"]);
            }
            InputHandler.CreateSendAction(["get", "lantern"]);
            InputHandler.CreateSendAction(["use", "batteries"]);
            InputHandler.CreateSendAction(["move", "basement"]);
            InputHandler.CreateSendAction(["use", "lantern"]);
            InputHandler.CreateSendAction(["use", "milk crates"]);
            while (!GameState.Current.CurrentLocation.BossDefeated && GameState.Current.Player.GetSugar() < 100)
            {
                InputHandler.CreateSendAction(["lick"]);
            }
            InputHandler.CreateSendAction(["get", "shovel"]);
            InputHandler.CreateSendAction(["get", "metal detector"]);
            InputHandler.CreateSendAction(["use", "water main"]);
            InputHandler.CreateSendAction(["move", "kitchen"]);
            InputHandler.CreateSendAction(["use", "sink"]);
            GameState.Current.InCombat = false;
            InputHandler.CreateSendAction(["move", "bathroom"]);
            InputHandler.CreateSendAction(["use", "sink"]);
            GameState.Current.InCombat = false;
            InputHandler.CreateSendAction(["move", "backyard"]);
            GameState.Current.InCombat = false;
            InputHandler.CreateSendAction(["use", "metal detector"]);
            InputHandler.CreateSendAction(["use", "shovel"]);
            InputHandler.CreateSendAction(["use", "switch"]);
            InputHandler.CreateSendAction(["move", "hidden room"]);
            InputHandler.CreateSendAction(["use", "knife"]);
            InputHandler.CreateSendAction(["use", "shovel"]);
            InputHandler.CreateSendAction(["use", "water bottle"]);
            while (!GameState.Current.CurrentLocation.BossDefeated && GameState.Current.Player.GetSugar() < 100)
            {
                InputHandler.CreateSendAction(["lick"]);
            }
            InputHandler.CreateSendAction(["use", "mints"]);
            InputHandler.CreateSendAction(["use", "mints"]);
            InputHandler.CreateSendAction(["use", "button"]);
        }

        private static void GrindXP()
        {
            while (GameState.Current.Player.GetSticks() < 9)
            {
                bool combat = true;
                CharacterCommand.SpawnEnemy("Pantry");
                while (combat)
                {
                    combat = CharacterCommand.AttackEnemy(true);
                }
            }
        }
    }
}
