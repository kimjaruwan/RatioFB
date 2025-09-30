using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class View_GenPO_MatrByOrderInPlanningModel
    {
        //public int Id { get; set; }
        [NotMapped]
        public string PoNo { get; set; }
        public string PlanningNo { get; set; }

        public string OrderNo { get; set; }
        public string SupplierCode { get; set; }
      
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }

        public string Color { get; set; }
        public string Size { get; set; }
        public string QtyUnit { get; set; }
        public string Style { get; set; }
        public decimal? PurQty { get; set; }

        public decimal? ReqQty { get; set; }



        [NotMapped]
        public int ItemNo { get; set; }

        [NotMapped]
        public int SeqNo { get; set; }



        public decimal? AlcOrder { get; set; }
    

  

        [NotMapped]
        public string CompanyCode { get; set; }

        







    }
}
