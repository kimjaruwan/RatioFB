
using System;
using System.ComponentModel.DataAnnotations;

namespace RfqEbr.Models.Table
{
    public class SewingApp
    {
        public int Id { get; set; }
        public string Line { get; set; }
        public string OrderNo { get; set; }
        public string Color { get; set; }
        public string TypeName { get; set; }
        public string Style { get; set; }
        public string ProgramCode { get; set; }
        public string Customer { get; set; }
        public string Season { get; set; }
        public string ShipDest { get; set; }

        public int ManPower { get; set; }
        public decimal SAM { get; set; }
        public DateTime SewStart { get; set; }
        public DateTime SewAssembly { get; set; }
        public DateTime SewFinish { get; set; }
        public DateTime ShipDate { get; set; }
        public DateTime ProdCfm { get; set; }
        public DateTime PSRDate { get; set; }




        public int SewDays { get; set; }
        public int LateDays { get; set; }

        public int PSRLates { get; set; }
        public int Qty { get; set; }
        public int Cut { get; set; }
        public int Emboss { get; set; }
        public int EMB { get; set; }
        public int QPrint { get; set; }
        public int Heat { get; set; }
        public int PRPad { get; set; }
        public int Fusing { get; set; }
        public int Bonding { get; set; }
        public int LaserCut { get; set; }
        public int Match { get; set; }
        public int Out { get; set; }
        public int Sew { get; set; }
        public int Qc { get; set; }
        public int BLQty { get; set; }
        public int BLCut { get; set; }
        public int BLEmboss { get; set; }
        public int BLEMB { get; set; }
        public int BLPrint { get; set; }
        public int BLHeat { get; set; }
        public int BLPRPad { get; set; }
        public int BLFusing { get; set; }
        public int BLBonding { get; set; }
        public int BLLaserCut { get; set; }
        public int BLMatch { get; set; }
        public int BLOut { get; set; }
        public int BLSew { get; set; }
        public int BLQc { get; set; }

        public string Decoration { get; set; }
        public string PackReady { get; set; }
        public string PrintReady { get; set; }
        public string DownReady { get; set; }

        public string UpReady { get; set; }
        public string FabricReady { get; set; }


        public string FabricClone { get; set; }
        public string UpClone { get; set; }
        public string DownClone { get; set; }

        public string PrintClone { get; set; }
        public string PackClone { get; set; }


        public string Remark { get; set; } = "";
        public string DueDateRemark { get; set; } = "";
        public int Status { get; set; }

        public int CloneId { get; set; }
        public DateTime CreateDate { get; set; }

        public string PlanningNo { get; set; }
        public string PurchaseStatus { get; set; }
        public DateTime? CutDate { get; set; } // รองรับ null ได้
        public DateTime? SewDate { get; set; }

    }
}
