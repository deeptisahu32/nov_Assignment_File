using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_assignment
{
    internal class GameChar_Prototype
    {
        public int Health { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public List<string> Skills { get; set; } = new List<string>();

        public GameChar_Prototype Clone()
        {
            return new GameChar_Prototype
            {
                Health = this.Health,
                Attack = this.Attack,
                Defense = this.Defense,
                Skills = new List<string>(this.Skills)
            };

        }
        public override string ToString()
        {
            return $"HP: {Health}, ATK: {Attack}, DEF: {Defense}, Skills: [{string.Join(", ", Skills)}]";
        }

        static void Main(string[] args)
        {

            Console.WriteLine("=== Prototype Pattern with List<string> Skills ===\n");

            // Base prototype: Warrior
            var warriorPrototype = new GameChar_Prototype
            {
                Health = 150,
                Attack = 40,
                Defense = 25,
                Skills = new List<string> { "Slash", "Shield Bash" }
            };

            // Clone to create multiple warriors (units)
            var warrior1 = warriorPrototype.Clone();
            var warrior2 = warriorPrototype.Clone();
            var warrior3 = warriorPrototype.Clone();


            // Optional: customize each clone without affecting others or the prototype
            warrior1.Defense += 5;                 // small buff
            warrior2.Skills.Add("Battle Cry");     // add a new skill to warrior2 only
            warrior3.Health += 20;                 // small health buff


            // Show all
            Console.WriteLine("Prototype (Warrior): " + warriorPrototype);
            Console.WriteLine("Warrior 1: " + warrior1);
            Console.WriteLine("Warrior 2: " + warrior2);
            Console.WriteLine("Warrior 3: " + warrior3);
            Console.WriteLine("Prototype (Warrior): " + warriorPrototype);


        }
    }
}
