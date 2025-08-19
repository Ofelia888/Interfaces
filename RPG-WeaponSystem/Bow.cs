using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_WeaponSystem
{
    internal class Bow : IWeapon
    {
        public int Durability { get; set; }
        public int Power { get; set; }
        public Bow()
        {
            Durability = 40;
            Power = 0;
        }
        public string Attack(IWeapon target)
        {
            Random random = new Random();
            Power = random.Next(5, 16);
            target.Durability -= Power;

            return $"Swift Bow shoots 3 roaming arrows into the air...\n{target.GetType().Name}'s damaged by {Power}";
        }
    }
}
