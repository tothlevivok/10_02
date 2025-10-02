using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class Brand
    {
        public int id { get; set; }
        public string name { get; set; }
        public int startYear { get; set; }
        public string country { get; set; }
        public int makeYear { get; set; }

        public override string ToString()
        {
            return $"{id}: {name}, {country}, {startYear}, {makeYear}";
        }
    }
}
