using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class View_GenPO_CheckCfmSameSuppModel
    {

        public int Id { get; set; }

        public string PlanningNo { get; set; }
        public string OrderNo { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public int MatrConfirm { get; set; }

        public int Cover { get; set; }

        public string CoverBy { get; set; }

        public string Supplier { get; set; }

        

        public bool CfmSameSupplier { get; set; }

    }
}
