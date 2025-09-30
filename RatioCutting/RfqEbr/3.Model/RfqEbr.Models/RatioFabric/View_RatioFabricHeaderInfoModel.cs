using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.RatioFabric
{
    public class View_RatioFabricHeaderInfoModel
    {

        public string Factory { get; set; }
        public string PlanningNo { get; set; }
        public int ReviseNo { get; set; }
        public DateTime? PlanningDate { get; set; }
        public string ProgramCode { get; set; }
        public string Customer { get; set; }
        public string Season { get; set; }
        public string CloseStatus { get; set; }
        public string PurchaseStatus { get; set; }
        public string PlanningStatus { get; set; }
        public string OrderNo { get; set; }
        public string Style { get; set; }
        public string Division { get; set; }
        public string sOrderSeason { get; set; }
        public string sCustomer { get; set; }   
        public int OrderQty { get; set; }  
    }
}
