using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class View_GenPO_NonSuppModel
    {
        public int Id { get; set; }

        public string PlanningNo { get; set; }
        public string OrderNo { get; set; }
        public DateTime Shipdate { get; set; }
        public string Shipdest { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
     



    }
}
