using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_WeaponSystem
{
    internal class Staff : IWeapon
    {
        public int Durability { get; set; }
        public int Power { get; set; }
        public Staff()
        {
            Durability = 45;
            Power = 0;
        }

        public string Attack(IWeapon target)
        {
            Power += 5;
            target.Durability -= Power;

            return $"Magic Staff summons arcane sparkles~ .*.+\n{target.GetType().Name}'s damaged by {Power}";
        }
    }
}
