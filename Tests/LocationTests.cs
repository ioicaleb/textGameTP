using TPGame.Models;
using TPGame.Handlers;
using TPGame.Commands;
using TPGame;
    
namespace Tests
{
    [TestClass]
    [DoNotParallelize]
    public class LocationTests
    {
        [TestMethod]
        public void CanCreateMap()
        {
            //Arrange
            GameState.NewGame();

            //Act
            List<Room> result = GameState.Current.Rooms;

            //Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void CanConvertLocationToString()
        {
            //Arrange
            GameState.NewGame();
            string location = "bathroom";

            //Act
            Room result = CollectionsHandler.CheckRoom(location);

            //Assert
            Assert.AreEqual("Bathroom", result.Name);
        }

        [TestMethod]
        [DataRow(1.0, true)]
        [DataRow(0.0, false)]
        public void EncounterChecksCorrectly(double num, bool expected)
        {
            //Arrange
            GameState.NewGame();
            DialogueHandler.SkipDelays = true;
            Room testRoom = new()
            {
                EncounterChance = num
            };

            //Act
            bool result = testRoom.RollEncounter();

            //Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public async Task CurrentLocationChanges()
        {
            //Arrange
            GameState.NewGame();
            string location = "bathroom";
            DialogueHandler.SkipDelays = true;

            //Assert
            Assert.IsTrue(await RoomCommand.ChangeRoom(location));
        }

        [TestMethod]
        public void CurrentLocationStartsinMB()
        {
            //Arrange
            GameState.NewGame();
            Room? place = null;

            //Act
            foreach (Room room in GameState.Current.Rooms)
            {
                if (room.Name == GameState.Current.CurrentLocation.Name)
                {
                    place = room;
                }
            }


            //Assert
            Assert.AreEqual("Master Bedroom", place?.Name);
            Assert.AreSame(CollectionsHandler.CheckRoom("Master Bedroom"), GameState.Current.CurrentLocation);
        }
    }
}
