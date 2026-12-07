using System;
using TPGame.Dictionaries;

namespace TPGame.Models
{
    public class Enemy
    {
        private readonly string[] Flavors = ["cherry", "chocolate", "orange", "grape", "raspberry"];
        public string Name;
        public int Health = 10;

        public Enemy()
        {
            Name = Flavors[Random.Shared.Next(0, 5)];
        }

        public Enemy(string bossName)
        {
            Name = bossName;
            Health = bossName switch
            {
                Names.Bishop => 20,
                Names.Knight => 40,
                Names.Rook => 60,
                Names.King => 180,
                _ => 999
            };
        }

    }
}
