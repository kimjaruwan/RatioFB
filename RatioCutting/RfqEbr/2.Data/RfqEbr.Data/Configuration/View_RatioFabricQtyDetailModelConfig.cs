using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.RatioFabric;

namespace RfqEbr.Data.Configuration
{
    public class View_RatioFabricQtyDetailModelConfig : EntityTypeConfiguration<View_RatioFabricQtyDetailModel>
    {
        public View_RatioFabricQtyDetailModelConfig()
        {
            ToTable("View_RatioFabricQtyDetail");

            // 🔑 Composite Key (OrderNo, SizeID, ColorID) เพราะเป็น unique ต่อแถว
            HasKey(e => new { e.OrderNo, e.SizeID, e.ColorID });

            // String properties
            //Property(e => e.OrderNo).HasMaxLength(50);
            Property(e => e.Style).HasMaxLength(100);
            Property(e => e.GarmentColor).HasMaxLength(100);
            Property(e => e.Sizx).HasMaxLength(20);
            Property(e => e.ColorCode).HasMaxLength(50);

            // Decimal precision
            Property(e => e.Qty);

            // Int properties
            //Property(e => e.SizeID);
            //Property(e => e.ColorID);
        }
    }
}
