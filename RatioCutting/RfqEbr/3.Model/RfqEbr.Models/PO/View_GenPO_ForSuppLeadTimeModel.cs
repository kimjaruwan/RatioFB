using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class View_GenPO_ForSuppLeadTimeModel
    {
        public string SupplierCode { get; set; }

        public string SupplierName { get; set; }

        public string Currency { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }

        public string Country { get; set; }
    }
}
