using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class PoGenn_Ratio
    {

        public int Id { get; set; }

        public string PlanningNo { get; set; }
        public string OrderNo { get; set; }

        public string MatrClass { get; set; }

        public string MatrCode { get; set; }

        public string Color { get; set; }

        public decimal ReqQty { get; set; }

        public decimal RatioQty { get; set; }

        public string Unit { get; set; }

        public bool IsActive { get; set; } = true;


        public DateTime CreateDate { get; set; } = DateTime.Now;

        public string CreateBy { get; set; }

    }
}
