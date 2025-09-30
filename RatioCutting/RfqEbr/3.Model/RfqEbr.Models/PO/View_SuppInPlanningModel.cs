using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class View_SuppInPlanningModel
    {
        public int Id { get; set; }

        public string Supplier { get; set; }

        public string SupplierName { get; set; }

        public string Contact { get; set; }


        //PaymentTerm
        //CreditDay
        public string PaymentTerm { get; set; }

        public int? CreditDay { get; set; }


        //public string PayTerm { get; set; }

        public string Currency { get; set; }

        public string Season { get; set; }

        public DateTime ETDDate { get; set; }

        public DateTime ETADate { get; set; }
        public DateTime FinalETADate { get; set; }
        public DateTime ExFacDate { get; set; }

        public DateTime ETAYptDate { get; set; }

        public string PlanningNo { get; set; }

        public string Factory { get; set; }

        //'' AS ETDDate, '' AS ETADate, '' AS FinalETADate, '' AS ExFacDate, '' AS ETAYptDate,

        public string Country { get; set; }

        public string PoGenerate { get; set; } //เอาไว้ รับเลข Gen PO


        public string WarehouseIN { get; set; }

        public string TypePO { get; set; }
        public string TypeImport { get; set; }
        public string CompanyCode { get; set; }

     

        public string PaymentDetail { get; set; }
        public string PriceTerm { get; set; }

        public bool CheckSupp { get; set; }


        //WarehouseIN
        //TypePO
        //TypeImport


    }
}
