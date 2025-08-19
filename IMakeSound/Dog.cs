using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalSounds
{
    internal class Dog : IMakeSound
    {
        public string MakeSound()
        {
            return "Woof";
        }
    }
}
