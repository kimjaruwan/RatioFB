using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class PoGenn_MatrInPlanningStatusConfig : EntityTypeConfiguration<PoGenn_MatrInPlanningStatus>
    {
        public PoGenn_MatrInPlanningStatusConfig()
        {
            ToTable("MatrInPlanningStatus");

            HasKey(t => t.Id);

            Property(t => t.PlanningNo).HasMaxLength(100);
            Property(t => t.SupplierCode).HasMaxLength(100);
            Property(t => t.SupplierName).HasMaxLength(255);
            Property(t => t.MatrClass).HasMaxLength(100);
            Property(t => t.MatrCode).HasMaxLength(100);
            Property(t => t.Color).HasMaxLength(100);
            Property(t => t.Size).HasMaxLength(100);
            Property(t => t.Description).HasMaxLength(255);
            Property(t => t.QtyUnit).HasMaxLength(50);
            Property(t => t.Currency).HasMaxLength(10);
            Property(t => t.PONo).HasMaxLength(50);
            Property(t => t.TypeName).HasMaxLength(100); // ✅ เพิ่ม
            Property(t => t.Status).HasMaxLength(50);    // ✅ เพิ่ม

            Property(t => t.ReqQty).HasPrecision(18, 4);
            Property(t => t.RatioFB).HasPrecision(18, 4);
            Property(t => t.StkQty).HasPrecision(18, 4);
            Property(t => t.FreeQty).HasPrecision(18, 4);
            Property(t => t.PurQty).HasPrecision(18, 4);
            Property(t => t.AlcOrder).HasPrecision(18, 4);
            Property(t => t.PoQty).HasPrecision(18, 4);
        }
    }

}
