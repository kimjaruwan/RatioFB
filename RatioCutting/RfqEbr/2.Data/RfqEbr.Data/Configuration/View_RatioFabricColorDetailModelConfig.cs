using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.RatioFabric;

namespace RfqEbr.Data.Configuration
{
    public class View_RatioFabricColorDetailModelConfig : EntityTypeConfiguration<View_RatioFabricColorDetailModel>
    {
        public View_RatioFabricColorDetailModelConfig()
        {
            ToTable("View_RatioFabricColorDetail");

            // 🔑 Composite Key
            HasKey(e => new { e.OrderNo, e.MatrClass, e.MatrCode, e.MatrItemNo, e.MatrColor, e.GmtColorID });

            Property(e => e.Style).HasMaxLength(100);
            Property(e => e.UsageSpec).HasMaxLength(100);


            Property(e => e.mrpUCons).HasColumnType("decimal").HasPrecision(18, 4);
            Property(e => e.Unit).HasMaxLength(20);
            Property(e => e.PerGmt);

            Property(e => e.ItemConfirm);
            Property(e => e.ColorGrp).HasMaxLength(50);
     
            Property(e => e.GmtColor).HasMaxLength(100);
            Property(e => e.ColorWay).HasMaxLength(100);
        }
    }
}
