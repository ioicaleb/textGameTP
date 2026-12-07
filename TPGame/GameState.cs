using System.Collections.Generic;
using TPGame.Models;
using TPGame.Items;
using TPGame.Interactables;
using TPGame.Rooms;
using TPGame.Dictionaries;
using TPGame.Commands;
using TPGame.IO;

namespace TPGame
{
    /// <summary>
    /// Represents the state of the game, including the player's inventory, current location, and other game-related data.
    /// </summary>
    public class GameState
    {
        public static GameState Current { get; private set; }
        public List<Item> Inventory {get; set;}
        public List<Room> Rooms {get; set;}
        public Item[] AllItems {get; set;}
        public Interactable[] AllInteractables {get; set;}
        public Room CurrentLocation { get; set; }
        public bool InCombat { get; set; }
        public Player Player { get; set; } = new();
        public Enemy Lollipop { get; set; } = new();
        public bool GameOver {get; set;} = false;
        public string GetCurrentLocation() => CurrentLocation.Name;
        public static IGameIO IO { get; set; } = new ConsoleIO();
        public static void NewGame() => Current = new GameState();

        public GameState()
        {
            Inventory = [];
            InCombat = false;
            GameOver = false;
            Player = new Player();
            Lollipop = new Enemy();
            Rooms =
            [
                new Attic(),
                new Backyard(),
                new Basement(),
                new Bathroom(),
                new DiningRoom(),
                new Garage(),
                new GuestBedroom(),
                new Kitchen(),
                new LivingRoom(),
                new MasterBedroom(),
                new Office(),
                new Pantry()
            ];
            AllItems =
            [
                new Batteries(),
                new CampingLantern(),
                new Dentures(),
                new Guard(),
                new HintList(),
                new Key(),
                new Knife(),
                new Ladder(),
                new MetalDetector(),
                new Mints(),
                new Shovel(),
                new ToolBelt(),
                new WaterBottle()
            ];
            AllInteractables =
            [
                new Bathtub(),
                new Bed(Names.MasterBedroom),
                new Bed(Names.GuestBedroom),
                new BuriedSwitch(),
                new EndGame(),
                new Cabinet(),
                new Candles(),
                new Chair(),
                new Car(),
                new Chest(),
                new Closet(),
                new Computer(),
                new Couch(),
                new CraftBench(),
                new Desk(),
                new Dresser(),
                new Fridge(),
                new Furnace(),
                new HomeGym(),
                new LawnMower(),
                new LightSwitch(),
                new MedicineCabinet(),
                new MilkCrates(),
                new Nightstand(),
                new Sander(),
                new Sink(Names.Kitchen),
                new Sink(Names.Bathroom),
                new Table(),
                new Toilet(),
                new Towel(),
                new WaterBowl(),
                new WaterMain()
            ];
            CurrentLocation = Rooms.Find(r => r.Name == Names.MasterBedroom);
        }
    }
}
