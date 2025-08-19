using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintDocuments
{
    public class Invoice : IPrintable
    {
        public string Print()
        {
            return $"{GetType().Name}:\n--this is invoice--";
        }
    }
}
