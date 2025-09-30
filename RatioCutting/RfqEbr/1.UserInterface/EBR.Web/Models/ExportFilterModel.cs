using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EBR.Web.Models
{
    public class ExportFilterModel
    {
        public string PlanningNo { get; set; }
        public string SupplierCode { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
    }
}