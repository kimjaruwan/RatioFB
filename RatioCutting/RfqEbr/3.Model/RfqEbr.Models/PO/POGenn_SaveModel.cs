using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_SaveModel
    {
        public POGenn_HeaderModel Header { get; set; }
        public List<POGenn_DetailModel> Details { get; set; }

    }
}
