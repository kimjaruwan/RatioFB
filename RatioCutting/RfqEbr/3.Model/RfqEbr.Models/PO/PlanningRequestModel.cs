using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class PlanningRequestModel
    {
        //public int Id { get; set; }
        public string PlanningNo { get; set; }
        public int ReviseNo { get; set; }
        public DateTime PlanningDate { get; set; }
        public DateTime ShipDate { get; set; }
        public string ProgramCode { get; set; }
        public string Customer { get; set; }
        public string Season { get; set; }
        public string StatusPlanningNo { get; set; }
        public string CountPONo { get; set; }


        //public int PONoQty { get; set; }

        public string YPTPODepartment { get; set; }

        



    }
}
