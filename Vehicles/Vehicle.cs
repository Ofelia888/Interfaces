using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicles
{
    internal class Vehicle : IDriveable
    {
        public string Brand { get; set; }

        public string Start()
        {
            return $"{Brand} has started";
        }
        public string Stop()
        {
            return $"{Brand} has stopped";
        }
    }
}
