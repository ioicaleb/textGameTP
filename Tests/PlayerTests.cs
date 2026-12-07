using TPGame;
using TPGame.Handlers;


namespace Tests
{
    [TestClass]
    [DoNotParallelize]
    public class PlayerTests
    {
        [TestMethod]
        public void SugarLevelIncrements()
        {
            //Arrange
            GameState.NewGame();

            //Act
            GameState.Current.Player.IncrementSugar();
            int result = GameState.Current.Player.GetSugar();

            //Assert
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void EatCandyIncreasesExperience()
        {
            //Arrange
            GameState.NewGame();
            DialogueHandler.SkipDelays = true;
            
            //Act
            GameState.Current.Player.EatCandy();
            int result = GameState.Current.Player.GetSticks();

            //Assert
            Assert.AreEqual(1, result);
        }
    }
}
