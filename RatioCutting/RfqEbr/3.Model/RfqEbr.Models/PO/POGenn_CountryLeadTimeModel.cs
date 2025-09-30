using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_CountryLeadTimeModel
    {
        public string CountryCode { get; set; }        // Computed column (e.g. '001', '002')
        public string CountryName { get; set; }
        public int TransitDays { get; set; }

        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }

        public DateTime? LastUpdate { get; set; }
        public string UpdateBy { get; set; }

        public bool IsActive { get; set; }
        public string CompanyCode { get; set; }
        public string ETDDay { get; set; }
    }
}
