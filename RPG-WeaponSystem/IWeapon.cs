using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_WeaponSystem
{
    internal interface IWeapon
    {
        int Durability { get; set; }
        int Power { get; set; }
        string Attack(IWeapon target);
    }
}
