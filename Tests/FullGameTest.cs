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
        public async Task TestFullGame()
        {
            //Arrange
            GameState.NewGame();
            DialogueHandler.SkipDelays = true;

            //Act
            await PlayGameForMe();
            
            //Assert
            Assert.IsTrue(GameState.Current.GameOver);
        }
    
        public static async Task PlayGameForMe()
        {
            await InputHandler.CreateSendAction(["use", "light switch"]);
            await InputHandler.CreateSendAction(["get", "tool belt"]);
            await InputHandler.CreateSendAction(["move", "kitchen"]);
            await InputHandler.CreateSendAction(["get", "knife"]);
            await InputHandler.CreateSendAction(["get", "water bottle"]);
            await InputHandler.CreateSendAction(["use", "water bowl"]);
            await InputHandler.CreateSendAction(["use", "water bottle"]);
            GameState.Current.InCombat = false;
            await InputHandler.CreateSendAction(["move", "living room"]);
            await InputHandler.CreateSendAction(["get", "mints"]);
            await InputHandler.CreateSendAction(["get", "key"]);
            GameState.Current.InCombat = false;
            await InputHandler.CreateSendAction(["move", "guest bedroom"]);
            await InputHandler.CreateSendAction(["get", "guard"]);
            GameState.Current.InCombat = false;
            await InputHandler.CreateSendAction(["move", "bathroom"]);
            await InputHandler.CreateSendAction(["get", "dentures"]);
            await InputHandler.CreateSendAction(["use", "toilet"]);
            await InputHandler.CreateSendAction(["use", "water bottle"]);
            GameState.Current.InCombat = false;
            await InputHandler.CreateSendAction(["move", "office"]);
            await InputHandler.CreateSendAction(["get", "batteries"]);
            GameState.Current.InCombat = false;
            GrindXP();
            await InputHandler.CreateSendAction(["move", "garage"]);
            await InputHandler.CreateSendAction(["use", "key"]);
            await InputHandler.CreateSendAction(["use", "sander"]);
            while (!GameState.Current.CurrentLocation.BossDefeated && GameState.Current.Player.GetSugar() < 100)
            {
                await InputHandler.CreateSendAction(["lick"]);
            }
            await InputHandler.CreateSendAction(["use", "knife"]);
            await InputHandler.CreateSendAction(["get", "ladder"]);
            await InputHandler.CreateSendAction(["move", "attic"]);
            await InputHandler.CreateSendAction(["use", "ladder"]);
            await InputHandler.CreateSendAction(["use", "home gym"]);
            while (!GameState.Current.CurrentLocation.BossDefeated && GameState.Current.Player.GetSugar() < 100)
            {
                await InputHandler.CreateSendAction(["lick"]);
            }
            await InputHandler.CreateSendAction(["get", "lantern"]);
            await InputHandler.CreateSendAction(["use", "batteries"]);
            await InputHandler.CreateSendAction(["move", "basement"]);
            await InputHandler.CreateSendAction(["use", "lantern"]);
            await InputHandler.CreateSendAction(["use", "milk crates"]);
            while (!GameState.Current.CurrentLocation.BossDefeated && GameState.Current.Player.GetSugar() < 100)
            {
                await InputHandler.CreateSendAction(["lick"]);
            }
            await InputHandler.CreateSendAction(["get", "shovel"]);
            await InputHandler.CreateSendAction(["get", "metal detector"]);
            await InputHandler.CreateSendAction(["use", "water main"]);
            await InputHandler.CreateSendAction(["move", "kitchen"]);
            await InputHandler.CreateSendAction(["use", "sink"]);
            GameState.Current.InCombat = false;
            await InputHandler.CreateSendAction(["move", "bathroom"]);
            await InputHandler.CreateSendAction(["use", "sink"]);
            GameState.Current.InCombat = false;
            await InputHandler.CreateSendAction(["move", "backyard"]);
            GameState.Current.InCombat = false;
            await InputHandler.CreateSendAction(["use", "metal detector"]);
            await InputHandler.CreateSendAction(["use", "shovel"]);
            await InputHandler.CreateSendAction(["use", "switch"]);
            await InputHandler.CreateSendAction(["move", "hidden room"]);
            await InputHandler.CreateSendAction(["use", "knife"]);
            await InputHandler.CreateSendAction(["use", "shovel"]);
            await InputHandler.CreateSendAction(["use", "water bottle"]);
            while (!GameState.Current.CurrentLocation.BossDefeated && GameState.Current.Player.GetSugar() < 100)
            {
                await InputHandler.CreateSendAction(["lick"]);
            }
            await InputHandler.CreateSendAction(["use", "mints"]);
            await InputHandler.CreateSendAction(["use", "mints"]);
            await InputHandler.CreateSendAction(["use", "button"]);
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
