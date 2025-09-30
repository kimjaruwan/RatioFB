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
    public class POGenn_TemplateJobLotConfig : EntityTypeConfiguration<POGenn_TemplateJobLot>
    {

        public POGenn_TemplateJobLotConfig() {

            ToTable("View_GenPO_TemplateJobLot");

            // ไม่มี Primary Key เพราะเป็น View
            HasKey(t => new { t.LotNo, t.MatrCode, t.OrderNo }); // ใช้ key composite ตามความเหมาะสม

            Property(t => t.LotNo).HasMaxLength(100);
            Property(t => t.Warehouse).HasMaxLength(10);
            Property(t => t.TrxDateDate);
            Property(t => t.LotRef).HasMaxLength(255);
            Property(t => t.MatrClass).HasMaxLength(10);
            Property(t => t.MatrCode).HasMaxLength(100);
            Property(t => t.LotRemark).HasMaxLength(255);
            Property(t => t.Supp).HasMaxLength(10);
            Property(t => t.BinNumber).HasMaxLength(100);
            Property(t => t.QtyUnit).HasMaxLength(10);
            Property(t => t.SysOwner).HasMaxLength(10);
            Property(t => t.Color).HasMaxLength(100);
            Property(t => t.Sizx).HasMaxLength(50);
            Property(t => t.SuppColor).HasMaxLength(100);
            Property(t => t.OrderNo).HasMaxLength(100);
            Property(t => t.Style).HasMaxLength(100);
            Property(t => t.AlcColor).HasMaxLength(100);
            Property(t => t.AlcSize).HasMaxLength(50);
        }
    }
    
}
