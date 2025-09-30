using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_TemplatePO
    {
        public string PlanningNo { get; set; }
        public string PONo { get; set; } = string.Empty;
        public string Prefix { get; set; }
        public string SuppCode { get; set; }
        public string SupplierName { get; set; }
        public DateTime? IssDate { get; set; }
        public string Season { get; set; }
        public string Currency { get; set; }
        public string PaymentTerm { get; set; }
        public string PriceTerm { get; set; }

        public string ExtTerm1 { get; set; }
        public string ExtTerm2 { get; set; }
        public string ExtTerm3 { get; set; }
        public string ExtTerm4 { get; set; }
        public string ExtTerm5 { get; set; }
        public string ExtTerm6 { get; set; }
        public string ExtTerm7 { get; set; }
        public string ExtTerm8 { get; set; }
        public string ExtTerm9 { get; set; }
        public string ExtTerm10 { get; set; }

        public int? VATRate { get; set; }
        public string PriceIncVAT { get; set; }
        public string SysOwner { get; set; }
        public string ShipBy { get; set; }

        public DateTime? ETDDate { get; set; }
        public DateTime? ETADate { get; set; }
        public string ShipTo { get; set; }
        public string ShipToName { get; set; }
        public string FinalTo { get; set; }
        public string FinalToName { get; set; }
        public DateTime? EtaFinal { get; set; }

        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public string ItemNo { get; set; }
        public string Description { get; set; }
        public string Specification { get; set; }
        public string Article { get; set; }

        public string ExtendedPOTerm1 { get; set; }
        public string ExtendedPOTerm2 { get; set; }
        public string ExtendedPOTerm3 { get; set; }
        public string ExtendedPOTerm4 { get; set; }
        public string ExtendedPOTerm5 { get; set; }
        public string ExtendedPOTerm6 { get; set; }
        public string ExtendedPOTerm7 { get; set; }
        public string ExtendedPOTerm8 { get; set; }
        public string ExtendedPOTerm9 { get; set; }
        public string ExtendedPOTerm10 { get; set; }

        public string ColorDetail { get; set; }
        public string SuppColorDetail { get; set; }
        public string SizeDetail { get; set; }

        public decimal? QtyDetail { get; set; }
        public decimal? PriceDetail { get; set; }

        public string ColorAlc { get; set; }
        public string SizxAlc { get; set; } // แก้จาก SizxAlc
        public string OrderAlc { get; set; }
        public string StyleAlc { get; set; }

        public decimal? QtyAlc { get; set; }
        public decimal? PriceAlc { get; set; }


        public string GroupSize { get; set; }
        public int SizeSortId { get; set; }

        public string YPTSizeCode { get; set; }
        
    }
}
