using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class MatrInPlanningNoModel
    {
        //public int Id { get; set; }
        public string PlanningNo { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }

        public string MatrClass { get; set; }
        public string MatrCode { get; set; }

        public string Color { get; set; }
        public string Size { get; set; }
        public string QtyUnit { get; set; }

        public string Currency { get; set; }
        public decimal? MasterPrice { get; set; }


        public decimal ReqQty { get; set; }

        public decimal? PercentLoss { get; set; }
        public decimal AddMatrLoss { get; set; }

        public decimal StkQty { get; set; }
        public decimal PurQty { get; set; }
        public string PONo { get; set; }




        public string Description { get; set; }
        public string Specification { get; set; }

        //public decimal? StkYPT { get; set; }
        public decimal? FreeQty { get; set; }

        public decimal? PoQty { get; set; }

        public decimal? MinReqQty { get; set; }

        public decimal? RatioFB { get; set; }

        //public string OrderNo { get; set; }

        public decimal? AlcOrder { get; set; }
        [NotMapped]
        public decimal? Price { get; set; }
        ////StkYPT = 0
        ////FreeQty = 0
        ////PoQty เอาจำนวน PurQty มาใส่
        ////RatioFB -> ถ้า MatrClass = FB เอาจำนวน ReqQty มาใส่

     
        public string GroupSize { get; set; }
        public int SizeSortId { get; set; }
    }
}
