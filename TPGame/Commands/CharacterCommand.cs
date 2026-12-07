using TPGame.Handlers;
using TPGame.Dictionaries;
using TPGame.Models;

namespace TPGame.Commands
{
    public static class CharacterCommand
    {
        public static bool AttackEnemy(bool combat)
        {
            if (!combat)
            {
                DialogueHandler.PrintLine("Save your licks for the candies.");
                return false;
            }
            else
            {
                GameState.Current.Player.IncrementLicks();
                int damage = GameState.Current.Player.RollDamage(); //Rolls for chance to critical. Writes "Chomp" if critical
                DialogueHandler.PrintLine($"You managed to get in {damage} licks!");
                GameState.Current.Lollipop.Health -= damage; //Reduces enemy health
                GameState.Current.Player.IncrementSugar(); //Increments sugar level after every attack

                if (GameState.Current.Lollipop.Health < 1)
                {
                    GameState.Current.Player.EatCandy(); //Writes end of battle text including sugar level and experience



                    if (GameState.Current.Player.GetSugar() > 99)
                    {
                        CommandHandler.LoseGame();
                        return false;
                    }

                    CollectionsHandler.CheckRoom(
                            GameState.Current.Lollipop.Name switch
                            {
                                Names.Bishop => Names.Garage,
                                Names.Knight => Names.Attic,
                                Names.Rook => Names.Basement,
                                Names.King => Names.HiddenRoom,
                                _ => ""
                            })?.DefeatBoss();
                    return false;

                }
                return true;
            }
        }

        public static void SpawnEnemy(string roomName)
        {
            GameState.Current.Lollipop = roomName switch
            {
                Names.Garage => new Enemy(Names.Bishop),
                Names.Attic => new Enemy(Names.Knight),
                Names.Basement => new Enemy(Names.Rook),
                Names.HiddenRoom => new Enemy(Names.King),
                _ => new Enemy(),
            };
            DialogueHandler.PrintLine("");
            switch (GameState.Current.Lollipop.Name)
            {
                case Names.Bishop:
                case Names.Knight:
                case Names.Rook:
                    DialogueHandler.PrintLine($"Oh, no! It's the {GameState.Current.Lollipop.Name}!");
                    break;
                case Names.King:
                    DialogueHandler.PrintLine($"The legends are true...", 65);
                    DialogueHandler.AddPause(300);
                    DialogueHandler.PrintLine($"It's the {GameState.Current.Lollipop.Name}!", 40);
                    break;
                default:
                    DialogueHandler.PrintLine($"Oh, no! A" + (GameState.Current.Lollipop.Name == "orange" ? "n" : "") + $" {GameState.Current.Lollipop.Name} pop has appeared!");
                    break;
            }
        }

        public static void AttackBoss(string message)
        {
            DialogueHandler.PrintLine(message);
            GameState.Current.Lollipop.Health = 0;
        }

        public static string AttackKing(int damage)
        {
            if (GameState.Current.Lollipop.Health >= damage)
            {
                GameState.Current.Lollipop.Health -= damage;
                return "The king still appears daunting and stoic.";
            }
            else 
            {
                GameState.Current.Lollipop.Health = 0;
                return "The king is nothing but a fragile shell now.";
            }
        }
    }
}