using TPGame;
using TPGame.Models;
using TPGame.Handlers;
using TPGame.Dictionaries;
using TPGame.Commands;
using TPGame.Rooms;
using TPGame.Interactables;

namespace Tests
{
    [TestClass]
    [DoNotParallelize]
    public class BugFixTests
    {
        [TestMethod]
        public void BasementCanUseWBandCL()
        {
            //Arrange
            GameState.NewGame();

            //Act
            Room basement = CollectionsHandler.CheckRoom("Basement");

            //Assert
            Assert.Contains(Names.CampingLantern, basement.UsableItems);
            Assert.Contains(Names.WaterBottle, basement.UsableItems);
        }

        [TestMethod]
        public async Task CanUseKnifeOnKing()
        {
            //Arrange
            GameState.NewGame();
            DialogueHandler.SkipDelays = true;

            //Act
            while (GameState.Current.Player.GetSticks() < 11)
            {
                GameState.Current.Player.EatCandy();
            }
            GameState.Current.Inventory.Add(CollectionsHandler.VerifyItem(Names.Knife));
            CollectionsHandler.AddHiddenRoom();
            await RoomCommand.ChangeRoom(Names.HiddenRoom);
            GameState.Current.Lollipop = new Enemy(Names.King);
            int initialHealth = GameState.Current.Lollipop.Health;
            await InputHandler.CreateSendAction(["use", Names.Knife]);

            //Assert
            Assert.IsLessThan(initialHealth, GameState.Current.Lollipop.Health);
        }

        [TestMethod]
        public async Task KnifeOnlyMakesOneLadder()
        {
            //Arrange
            GameState.NewGame();
            DialogueHandler.SkipDelays = true;

            //Act
            GameState.Current.Inventory.Add(CollectionsHandler.VerifyItem(Names.Knife));
            int i = 0;
            while (i < 10)
            {
                GameState.Current.Player.EatCandy();
                i++;
            }
            CollectionsHandler.CheckRoom(Names.Garage).DefeatBoss();
            await RoomCommand.ChangeRoom(Names.Garage);
            await InputHandler.CreateSendAction(["use", Names.Knife]);
            await InputHandler.CreateSendAction(["use", Names.Knife]);

            //Assert
            Assert.AreEqual(1, CollectionsHandler.CheckRoom(Names.Garage).GetItems.Count(x => x == Names.Ladder));
        }

        [TestMethod]
        public void TakingKnifeChangesKitchenDescription()
        {
            //Arrange
            GameState.NewGame();
            DialogueHandler.SkipDelays = true;

            //Act
            Kitchen kitchen = (Kitchen)CollectionsHandler.CheckRoom(Names.Kitchen);
            string description = kitchen.Description;
            kitchen.KnifeTaken = true;

            //Assert
            Assert.AreNotEqual(description, kitchen.Description);
        }

        [TestMethod]
        public void WaterMainChangesDescription()
        {
            //Arrange
            GameState.NewGame();
            DialogueHandler.SkipDelays = true;

            //Act
            WaterMain waterMain = (WaterMain)CollectionsHandler.VerifyInteractable(Names.WaterMain);
            string description = waterMain.Description;
            waterMain.UseInteractable();
            string onDescription = waterMain.Description;

            //Assert
            Assert.AreNotEqual(description, onDescription);
        }

        [TestMethod]
        public void RoomsStartLocked()
        {
            //Arrange
            GameState.NewGame();

            //Assert
            Assert.IsTrue(CollectionsHandler.CheckRoom(Names.Basement).Locked);
            Assert.IsTrue(CollectionsHandler.CheckRoom(Names.Garage).Locked);
            Assert.IsTrue(CollectionsHandler.CheckRoom(Names.Attic).Locked);
            Assert.IsNull(CollectionsHandler.CheckRoom(Names.HiddenRoom));
        }

        [TestMethod]
        public void CanUseSinkWithoutWaterBottle()
        {
            //Arrange
            GameState.NewGame();
            DialogueHandler.SkipDelays = true;

            //Act
            WaterMain waterMain = (WaterMain)CollectionsHandler.VerifyInteractable(Names.WaterMain);
            waterMain.UseInteractable();
            Sink sink = (Sink)CollectionsHandler.VerifyInteractable(Names.KitchenSink);
            sink.UseInteractable();

            //Assert
            Assert.IsGreaterThan(0, sink.WaterLevel);
        }
    }
}