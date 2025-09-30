using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class OrderInPlanningNoModel
    {

        //public int Id { get; set; }


        public string PlanningNo { get; set; }
        public string OrderNo { get; set; }
        public DateTime? Shipdate { get; set; }

        public DateTime? CutDate { get; set; }
        public DateTime? PrintDate { get; set; }
        public DateTime? SewDate { get; set; }

        public string Shipdest { get; set; }
        public int ActualQty { get; set; }

        public string MatrCfm { get; set; }
    }
}
