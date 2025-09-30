using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_Header_logModel
    {
        public string PlanningNo { get; set; }
        public string RequestType { get; set; }
        public string PONo { get; set; }
        //public int? CheckDueNo { get; set; }
        //public int? GroupNo { get; set; }
        public DateTime? PODate { get; set; }
        public DateTime? DateCFYPT { get; set; }
        public string CompanyCode { get; set; }
        public string TypePO { get; set; }
        //public string TypePOLink { get; set; }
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
        //public double? ExchangeRate { get; set; }
        //public double? RateToTHB { get; set; }
        public string ShipBy { get; set; }
        public DateTime? ETDDate { get; set; }
        public DateTime? ETADate { get; set; }
        public DateTime? FinalETADate { get; set; }
        public DateTime? ExFacDate { get; set; }
        public DateTime? ETAYptDate { get; set; }
        //public int? Vatrate { get; set; }
        //public double? Amount { get; set; }
        //public double? AmountNoVat { get; set; }
        //public double? AmountTotal { get; set; }
        //public double? TotalVat { get; set; }
        //public double? TotalChange { get; set; }
        //public string PORemark { get; set; }
        //public string InternalNote { get; set; }
        public bool? YPTStatus { get; set; }
        //public bool? ClosePO { get; set; }
        public bool? CancelPO { get; set; }
        public string CancelPOBy { get; set; }
        public DateTime? CancelPODate { get; set; }
        //public bool? POReady { get; set; }
        //public DateTime? POReadyDate { get; set; }
        //public bool? SentMailApprove { get; set; }
        //public bool? PendingPO { get; set; }
        //public int? Revise { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        //public string EditBy { get; set; }
        //public DateTime? EditDate { get; set; }
        //public int? PreviousStep { get; set; }
        //public int? CurrentStep { get; set; }
        //public int ApproveTime { get; set; }
        //public string ShippingForm { get; set; }
        //public bool? CheckDue { get; set; }
        //public bool? CheckDueFinish { get; set; }
        //public DateTime? CheckDueDate { get; set; }
        //public DateTime? CheckDueDateFinish { get; set; }
        public string ShipTo { get; set; }
        //public string CurrencyWord { get; set; }
        //public string StatusUrgent { get; set; }
        //public bool? POComplete { get; set; }
        //public string POCharge { get; set; }
        public string YPTPODepartment { get; set; }
        //public bool ShowETAByAcc { get; set; }
        public string PurchaseType { get; set; }
        public bool StatusGenn { get; set; }

    }
}
