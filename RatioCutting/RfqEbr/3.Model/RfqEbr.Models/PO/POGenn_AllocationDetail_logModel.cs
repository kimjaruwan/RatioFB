using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_AllocationDetail_logModel
    {
        public string PoNo { get; set; }
        public int ItemNo { get; set; }
        public int SeqNo { get; set; }
        public string OrderNo { get; set; }
        public string Style { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public string Color { get; set; }
        public string Sizx { get; set; }
        public decimal OrdAlcQty { get; set; }
        public decimal RcvAlcQty { get; set; }
        public decimal LeftoverQty { get; set; }
        public string CompanyCode { get; set; }
        //CompanyCode

    }
}
