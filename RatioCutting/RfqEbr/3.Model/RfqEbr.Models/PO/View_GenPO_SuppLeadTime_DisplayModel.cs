using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class View_GenPO_SuppLeadTime_DisplayModel
    {
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public string Season { get; set; }
        public int? LT_FabricDays { get; set; }
        public int? TransitDays { get; set; }
        public int? ClearanceDays { get; set; }
        public int? RatioDays { get; set; }
        public int? TotalLeadTime { get; set; }
        public bool IsActive { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public string UpdateBy { get; set; }
        public string CompanyCode { get; set; }
        public string ETDDay { get; set; }
        
    }

}
