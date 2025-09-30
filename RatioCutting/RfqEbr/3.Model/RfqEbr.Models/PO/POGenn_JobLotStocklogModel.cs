using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_JobLotStocklogModel
    {
        public int Id { get; set; }
        public int LotID { get; set; }
        public string LotNo { get; set; }
        public string LotRef { get; set; }
        public string LotRemark { get; set; }
        public string BinNumber { get; set; }
        public string Warehouse { get; set; }
        public string OrderNo { get; set; }
        public string Style { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public decimal? OrderAlcQty { get; set; }
        public string QtyUnit { get; set; }
        public string CompanyCode { get; set; }
        public DateTime? LastUpdate { get; set; }

    }
}
