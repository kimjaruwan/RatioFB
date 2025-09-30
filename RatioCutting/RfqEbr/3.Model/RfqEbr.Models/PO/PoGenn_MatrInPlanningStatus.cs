using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class PoGenn_MatrInPlanningStatus
    {
        public int Id { get; set; }
        public string PlanningNo { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public string Description { get; set; }
        public string QtyUnit { get; set; }
        public string Currency { get; set; }
        public string PONo { get; set; }
        public decimal ReqQty { get; set; }
        public decimal? RatioFB { get; set; }
        public decimal StkQty { get; set; }
        public decimal? FreeQty { get; set; }
        public decimal PurQty { get; set; }
        public decimal? AlcOrder { get; set; }
        public decimal? PoQty { get; set; }
        public string TypeName { get; set; }     // ✅ ใหม่
        public string Status { get; set; }       // ✅ ใหม่
    }
}
