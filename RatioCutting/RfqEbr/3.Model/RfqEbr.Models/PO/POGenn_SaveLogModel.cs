using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_SaveLogModel
    {
        public POGenn_Header_logModel Header { get; set; }
        public List<POGenn_Detail_logModel> Details { get; set; }

    }
}
