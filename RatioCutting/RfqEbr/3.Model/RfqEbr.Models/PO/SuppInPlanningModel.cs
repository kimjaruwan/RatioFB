using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class SuppInPlanningModel
    {
        public int Id { get; set; }

        public string Supplier { get; set; }

        public string SupplierName { get; set; }

        public string Contact { get; set; }
        //PaymentTerm
        //CreditDay

        public string PaymentTerm { get; set; }

        public int CreditDay { get; set; }
        //public string PayTerm { get; set; }

    


        public string PaymentDetail { get; set; }

        public string PriceTerm { get; set; }

        public string Currency { get; set; }


        //WarehouseIN
        //TypePO
        //TypeImport

        public string WarehouseIN { get; set; }

        public string TypePO { get; set; }

        public string TypeImport { get; set; }




        public string Season { get; set; }

        public string PlanningNo { get; set; }

        public string Factory { get; set; }

        public string Country { get; set; }


  



        /* public string PoGenerate { get; set; }*/  //เอาไว้ รับเลข Gen PO

    }
}
