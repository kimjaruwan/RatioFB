using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class POGenn_AllocationDetail_logModelConfig : EntityTypeConfiguration<POGenn_AllocationDetail_logModel>
    {
        public POGenn_AllocationDetail_logModelConfig()
        {
            //ToTable("View_GenPO_MatrByOrderInPlanning");
            ToTable("POGenn_AllocationDetail_log");

            HasKey(e => new { e.PoNo, e.ItemNo, e.SeqNo });


            Property(e => e.OrderNo);
            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
            Property(e => e.Color);
            Property(e => e.Sizx);
      
            Property(e => e.OrdAlcQty)
                .HasPrecision(12, 4);
            Property(e => e.RcvAlcQty)
                .HasPrecision(12, 4);
            Property(e => e.LeftoverQty)
                .HasPrecision(12, 4);


            Property(e => e.CompanyCode);
            



        }
    }
}
