using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class View_MatrInPlanningNoModel
    {
        public int Id { get; set; }
        public string PlanningNo { get; set; }

        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }

        public string MatrClass { get; set; }
        public string MatrCode { get; set; }

        public string Color { get; set; }
        public string Size { get; set; }
        public string QtyUnit { get; set; }

        public string Currency { get; set; }
        public string MasterPrice { get; set; }


        public decimal ReqQty { get; set; }

        public decimal MatrLoss { get; set; }
        public decimal AddMatrLoss { get; set; }
    
        public decimal StkQty { get; set; }
        public decimal PurQty { get; set; }

 

        public string PONo { get; set; }

    }
}
