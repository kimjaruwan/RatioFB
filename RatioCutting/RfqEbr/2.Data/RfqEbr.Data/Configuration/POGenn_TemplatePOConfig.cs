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
    public class POGenn_TemplatePOConfig : EntityTypeConfiguration<POGenn_TemplatePO>
    {
        public POGenn_TemplatePOConfig()
        {

            ToTable("View_GenPO_TP");
            //ToTable("View_POGenn_TemplatePOPro");

            HasKey(t => new { t.PlanningNo, t.SuppCode, t.MatrClass, t.MatrCode, t.ColorDetail, t.SizeDetail, t.OrderAlc });

            Property(t => t.PlanningNo).HasMaxLength(40);
            Property(t => t.PONo).HasMaxLength(20);
            Property(t => t.Prefix).HasMaxLength(8);
            Property(t => t.SuppCode).HasMaxLength(20);
            Property(t => t.SupplierName).HasMaxLength(100);
            Property(t => t.Season).HasMaxLength(20);
            Property(t => t.Currency).HasMaxLength(6);
            Property(t => t.PaymentTerm).HasMaxLength(40);
            Property(t => t.PriceTerm).HasMaxLength(100);

            // Ext Terms
            Property(t => t.ExtTerm1).HasMaxLength(100);
            Property(t => t.ExtTerm2).HasMaxLength(100);
            Property(t => t.ExtTerm3).HasMaxLength(100);
            Property(t => t.ExtTerm4).HasMaxLength(100);
            Property(t => t.ExtTerm5).HasMaxLength(100);
            Property(t => t.ExtTerm6).HasMaxLength(100);
            Property(t => t.ExtTerm7).HasMaxLength(100);
            Property(t => t.ExtTerm8).HasMaxLength(100);
            Property(t => t.ExtTerm9).HasMaxLength(100);
            Property(t => t.ExtTerm10).HasMaxLength(100);

            Property(t => t.SysOwner).HasMaxLength(10);
            Property(t => t.MatrClass).HasMaxLength(10);
            Property(t => t.MatrCode).HasMaxLength(50);
            Property(t => t.ItemNo).HasMaxLength(10);
            Property(t => t.Description).HasMaxLength(200);
            Property(t => t.Specification).HasMaxLength(200);
            Property(t => t.Article).HasMaxLength(100);

            Property(t => t.IssDate).HasColumnType("datetime");
            Property(t => t.ETDDate).HasColumnType("datetime");
            Property(t => t.ETADate).HasColumnType("datetime");
            Property(t => t.EtaFinal).HasColumnType("datetime");

            Property(t => t.ShipTo).HasMaxLength(100);
            Property(t => t.ShipToName).HasMaxLength(200);
            Property(t => t.FinalTo).HasMaxLength(100);
            Property(t => t.FinalToName).HasMaxLength(200);
            Property(t => t.ShipBy).HasMaxLength(60);

            // Extended PO Terms
            Property(t => t.ExtendedPOTerm1).HasMaxLength(100);
            Property(t => t.ExtendedPOTerm2).HasMaxLength(100);
            Property(t => t.ExtendedPOTerm3).HasMaxLength(100);
            Property(t => t.ExtendedPOTerm4).HasMaxLength(100);
            Property(t => t.ExtendedPOTerm5).HasMaxLength(100);
            Property(t => t.ExtendedPOTerm6).HasMaxLength(100);
            Property(t => t.ExtendedPOTerm7).HasMaxLength(100);
            Property(t => t.ExtendedPOTerm8).HasMaxLength(100);
            Property(t => t.ExtendedPOTerm9).HasMaxLength(100);
            Property(t => t.ExtendedPOTerm10).HasMaxLength(100);

            Property(t => t.ColorDetail).HasMaxLength(100);
            Property(t => t.SuppColorDetail).HasMaxLength(60);
            Property(t => t.SizeDetail).HasMaxLength(32);
            Property(t => t.ColorAlc).HasMaxLength(60);
            Property(t => t.SizxAlc).HasMaxLength(32); // ✅ แก้จาก SizxAlc
            Property(t => t.OrderAlc).HasMaxLength(28);
            Property(t => t.StyleAlc).HasMaxLength(60);

            // Decimal
            Property(t => t.QtyDetail).HasColumnType("decimal").HasPrecision(18, 4);
            Property(t => t.PriceDetail).HasColumnType("decimal").HasPrecision(18, 4);
            Property(t => t.QtyAlc).HasColumnType("decimal").HasPrecision(18, 4);
            Property(t => t.PriceAlc).HasColumnType("decimal").HasPrecision(18, 4);
            Property(t => t.PriceIncVAT);


            //เพิ่ม
            Property(e => e.GroupSize);
            Property(e => e.SizeSortId);
            Property(e => e.YPTSizeCode);

            //YPTSizeCode
        }
    }
}
