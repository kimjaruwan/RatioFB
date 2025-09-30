using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.RatioFabric
{
    public class RatioPlanRow
    {

        public int Layer { get; set; }
        public int COM { get; set; }
        public Dictionary<string, int> Ratios { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> Values { get; set; } = new Dictionary<string, int>();
        public int Total { get; set; }
    }
}
