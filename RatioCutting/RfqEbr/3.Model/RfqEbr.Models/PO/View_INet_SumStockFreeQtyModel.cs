using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class View_INet_SumStockFreeQtyModel
    {

        public string LotID { get; set; }
        public string LotNo { get; set; }
        public string Warehouse { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public string Color { get; set; }
        public string Sizx { get; set; }
        public decimal? StkQty { get; set; }
        public decimal? StkAlcQty { get; set; }
        public decimal? StkFreeQty { get; set; }
        public string QtyUnit { get; set; }
    }
}
