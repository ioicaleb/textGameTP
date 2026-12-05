using TPGame.Handlers;
using TPGame.Dictionaries;
using TPGame.Models;

namespace TPGame.Commands
{
    public class CharacterCommand
    {
        public Player Player = new();
        public Enemy Lollipop = new();

        public bool AttackEnemy(bool combat)
        {
            if (!combat)
            {
                DialogueHandler.PrintLine("Save your licks for the candies.");
                return false;
            }
            else
            {
                Player.IncrementLicks();
                int damage = Player.RollDamage(); //Rolls for chance to critical. Writes "Chomp" if critical
                DialogueHandler.PrintLine($"You managed to get in {damage} licks!");
                Lollipop.Health -= damage; //Reduces enemy health
                Player.IncrementSugar(); //Increments sugar level after every attack

                if (Lollipop.Health < 1)
                {
                    Player.EatCandy(); //Writes end of battle text including sugar level and experience



                    if (Player.GetSugar() > 99)
                    {
                        CommandHandler.LoseGame();
                        return false;
                    }

                    Collections.VerifyRoom(
                            Lollipop.Name switch
                            {
                                "Bishop" => "Garage",
                                "Knight" => "Attic",
                                "Rook" => "Basement",
                                "King" => "Hidden Room",
                                _ => ""
                            })?.DefeatBoss();
                    return false;

                }
                return true;
            }
        }

        public void SpawnEnemy(string roomName)
        {
            InputHandler.Character.Lollipop = roomName switch
            {
                "Garage" => new Enemy("Bishop"),
                "Attic" => new Enemy("Knight"),
                "Basement" => new Enemy("Rook"),
                "Hidden Room" => new Enemy("King"),
                _ => new Enemy(),
            };
            DialogueHandler.PrintLine("");
            switch (InputHandler.Character.Lollipop.Name)
            {
                case "Bishop":
                case "Knight":
                case "Rook":
                    DialogueHandler.PrintLine($"Oh, no! It's the {InputHandler.Character.Lollipop.Name}!");
                    break;
                case "King":
                    DialogueHandler.PrintLine($"The legends are true...", 65);
                    DialogueHandler.AddPause(300);
                    DialogueHandler.PrintLine($"It's the {InputHandler.Character.Lollipop.Name}!", 40);
                    break;
                default:
                    DialogueHandler.PrintLine($"Oh, no! A" + (InputHandler.Character.Lollipop.Name == "orange" ? "n" : "") + $" {InputHandler.Character.Lollipop.Name} pop has appeared!");
                    break;
            }
        }

        public void AttackBoss(string message)
        {
            DialogueHandler.PrintLine(message);
            InputHandler.Character.Lollipop.Health = 0;
        }

        public string AttackKing(int damage)
        {
            if (InputHandler.Character.Lollipop.Health >= damage)
            {
                InputHandler.Character.Lollipop.Health -= damage;
                return "The king still appears daunting and stoic.";
            }
            else 
            {
                InputHandler.Character.Lollipop.Health = 0;
                return "The king is nothing but a fragile shell now.";
            }
        }
    }
}