using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_WeaponSystem
{
    internal class Sword : IWeapon
    {
        public int Durability { get; set; }
        public int Power { get; set; }
        public Sword()
        {
            Durability = 50;
            Power = 10;
        }
        public string Attack(IWeapon target)
        {
            target.Durability -= Power;

            return $"Powerful Sword cuts through the air with one solid strike!!!\n{target.GetType().Name}'s damaged by {Power}";
        }
    }
}
