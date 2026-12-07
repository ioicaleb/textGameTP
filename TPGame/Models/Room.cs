using System;
using System.Collections.Generic;
using TPGame.Dictionaries;

namespace TPGame.Models
{
    public class Room
    {
        public virtual string Description { get; set; } = "";
        public string Image { get; set; } = "";
        public string Name { get; set; }
        public double EncounterChance { get; set; }

        public virtual bool Locked { get; set; } = false;

        public List<string> GetItems { get; set; } = [];

        public List<string> UsableItems { get; set; } = [Names.ToolBelt, Names.WaterBottle, Names.Guard, Names.Dentures, Names.Mints, Names.Batteries];

        public List<string> Interactables { get; set; } = [];

        public bool BossDefeated { get; set; } = false;

        /// <summary>
        /// Gets a random number and checks it against the current locations encounter chance
        /// If the result is higher than the encounter chance, an encounter occurs
        /// </summary>
        public virtual bool RollEncounter() => EncounterChance > Random.Shared.NextDouble();

        public virtual void Unlock() { }

        public virtual void DefeatBoss() { }
    }
}
