using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_TemplateJobLot
    {
        public string LotNo { get; set; }
        public string Warehouse { get; set; }
        public DateTime TrxDateDate { get; set; }
        public string LotRef { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public string LotRemark { get; set; }
        public string Supp { get; set; }
        public string BinNumber { get; set; }
        public string QtyUnit { get; set; }
        public string SysOwner { get; set; }
        public string Color { get; set; }
        public string Sizx { get; set; }
        public string SuppColor { get; set; }
        public decimal? Qty { get; set; }
        public decimal? Amt { get; set; }
        public string OrderNo { get; set; }
        public string Style { get; set; }
        public string AlcColor { get; set; }
        public string AlcSize { get; set; }
        public decimal? AlcQty { get; set; }

    }
}
