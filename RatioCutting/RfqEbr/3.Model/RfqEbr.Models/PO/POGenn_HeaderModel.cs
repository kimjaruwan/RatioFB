using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_HeaderModel
    {

        public string PONo { get; set; }
        public string PlanningNo { get; set; }
        public string RequestType { get; set; }
        public DateTime? PODate { get; set; }
        public string CompanyCode { get; set; }
        public string TypePO { get; set; }
        public string TypeImport { get; set; }
        public string CustCode { get; set; }
        public string SuppCode { get; set; }
        public string SuppContact { get; set; }
        public string Season { get; set; }
        public string PaymentTerm { get; set; }
        public int? CreditDay { get; set; }
        public string PriceTerm { get; set; }
        public string PaymentDetail { get; set; }
        public string Currency { get; set; }
        public string ShipBy { get; set; }
        public DateTime? ETDDate { get; set; }
        public DateTime? ETADate { get; set; }
        public DateTime? FinalETADate { get; set; }
        public DateTime? ExFacDate { get; set; }
        public DateTime? ETAYptDate { get; set; }
        public decimal? Amount { get; set; }
        public string CreateBy { get; set; }
        //public DateTime? GennCreateDate { get; set; }
        public string EditBy { get; set; }
        public DateTime? EditDate { get; set; }
        public string ShippingForm { get; set; }
        public string ShipTo { get; set; }
        public string PurchaseType { get; set; }
        public bool? StatusGenn { get; set; }

        public bool? YPTStatus { get; set; }

        public DateTime? DateCFYPT { get; set; }

        public string YPTPODepartment { get; set; }

        public DateTime? CreateDate { get; set; }

        





        //public int? Cancel { get; set; }
    }
}
