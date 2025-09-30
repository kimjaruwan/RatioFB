using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace RfqEbr.Data.Configuration
{
    public class POGenn_Detail_logModelConfig : EntityTypeConfiguration<POGenn_Detail_logModel>
    {

        public POGenn_Detail_logModelConfig()
        {
            ToTable("POGenn_Detail_log");

            HasKey(e => new { e.PONo, e.ItemNo, e.SeqNo });

            //Property(e => e.PONo).HasColumnType("nvarchar(14)");
            //Property(e => e.ItemNo).HasColumnType("int");
            //Property(e => e.SeqNo).HasColumnType("int");
            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
            Property(e => e.Description);
            Property(e => e.Specification);
            Property(e => e.Color);
            Property(e => e.Size);
            Property(e => e.MasterPrice).HasColumnType("float");
            Property(e => e.Price).HasColumnType("float");
            Property(e => e.Unit);
            Property(e => e.Qty).HasColumnType("float");
            Property(e => e.ItemAmount).HasColumnType("float");
            //Property(e => e.ChargeDetail).HasColumnType("nvarchar(100)");
            //Property(e => e.ChargeType).HasColumnType("nvarchar(15)");
            //Property(e => e.ChargeValueType).HasColumnType("nvarchar(10)");
            //Property(e => e.ChargeValue).HasColumnType("numeric").HasPrecision(18, 2);
            //Property(e => e.ChargeAmt).HasColumnType("float");
            //Property(e => e.TotalAmount).HasColumnType("float");
            //Property(e => e.Remark).HasColumnType("nvarchar(150)");
            Property(e => e.HasSize);
            //Property(e => e.SuppColor).HasColumnType("nvarchar(30)");
            //Property(e => e.EXFacDate).HasColumnType("datetime");
            //Property(e => e.ETDDate).HasColumnType("datetime");
            //Property(e => e.ETADate).HasColumnType("datetime");
            //Property(e => e.ETAYptDate).HasColumnType("datetime");
            //Property(e => e.FinalETADate).HasColumnType("datetime");
            //Property(e => e.POComplete).HasColumnType("bit");

        }

    }
}
