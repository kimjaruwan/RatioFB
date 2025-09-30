using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class POGenn_DetailModelConfig : EntityTypeConfiguration<POGenn_DetailModel>
    {
        public POGenn_DetailModelConfig()
        {
            //ToTable("POGenn_Detail");
            ToTable("POMatr_Detail");
            HasKey(e => new { e.PONo, e.ItemNo, e.SeqNo });

            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
            Property(e => e.Color);
            Property(e => e.Size);
            Property(e => e.MasterPrice);
            Property(e => e.Price);
            Property(e => e.Unit);
            Property(e => e.Qty);
            Property(e => e.ItemAmount);
            Property(e => e.HasSize);
            Property(e => e.SuppColor);
            Property(e => e.EXFacDate).HasColumnType("date");
            Property(e => e.ETDDate).HasColumnType("date");
            Property(e => e.ETADate).HasColumnType("date");
            Property(e => e.ETAYptDate).HasColumnType("date");
            Property(e => e.FinalETADate).HasColumnType("date");
            Property(e => e.POComplete);

            Property(e => e.Description);
            Property(e => e.Specification);
         
    }
    }

}
