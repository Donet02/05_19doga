using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_19
{
    public class fish
    {
        public int id { get; set; }
        public string type { get; set; }
        public double weight { get; set; }

        public fish(string type, double weight)
        {
            this.type = type;
            this.weight = weight;
        }
        public override string ToString()
        {
            return $"az id-ja {id} a tipusa: {type}, a súlya {weight}";
        }
    }
}