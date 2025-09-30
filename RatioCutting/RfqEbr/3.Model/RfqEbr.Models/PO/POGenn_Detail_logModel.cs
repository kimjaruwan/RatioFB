using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.PO
{
    public class POGenn_Detail_logModel
    {
        public string PONo { get; set; }
        public int ItemNo { get; set; }
        public int SeqNo { get; set; }
        public string MatrClass { get; set; }
        public string MatrCode { get; set; }
        public string Description { get; set; }
        public string Specification { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public double? MasterPrice { get; set; }
        public double? Price { get; set; }
        public string Unit { get; set; }
        public double? Qty { get; set; }
        public double? ItemAmount { get; set; }



        //public string ChargeDetail { get; set; }
        //public string ChargeType { get; set; }
        //public string ChargeValueType { get; set; }
        //public decimal? ChargeValue { get; set; }
        //public double? ChargeAmt { get; set; }
        //public double? TotalAmount { get; set; }
        //public string Remark { get; set; }
        public bool? HasSize { get; set; }
        //public string SuppColor { get; set; }
        //public DateTime? EXFacDate { get; set; }
        //public DateTime? ETDDate { get; set; }
        //public DateTime? ETADate { get; set; }
        //public DateTime? ETAYptDate { get; set; }
        //public DateTime? FinalETADate { get; set; }
        //public bool? POComplete { get; set; }


        [NotMapped]
        public string QtyUnit { get; set; } // ชื่อไม่ตรงกัน -> หน่วย
        [NotMapped]
        public double? PurQty { get; set; } // ชื่อไม่ตรงกัน -> จำนวน Item ที่สั่ง


    }
}
