using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.RatioFabric
{
    public class View_RatioFabricQtyDetailModel
    {
        public string OrderNo { get; set; }
        public string Style { get; set; }

        public int SizeID { get; set; }
        public int ColorID { get; set; }

        public string GarmentColor { get; set; }
        public string Sizx { get; set; }

        public int Qty { get; set; }
        public string ColorCode { get; set; }
    }
}
