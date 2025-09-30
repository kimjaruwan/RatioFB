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
    public class VPOGenn_RatioConfig : EntityTypeConfiguration<VPOGenn_Ratio>
    {
        public VPOGenn_RatioConfig()
        {
            ToTable("VIEW_GenPO_Ratio");

            HasKey(e => e.Id);

           Property(e => e.Factory)
                          .HasMaxLength(10);

           Property(e => e.PlanningNo)
                .HasMaxLength(20);

           Property(e => e.OrderNo)
                .HasMaxLength(20);

           Property(e => e.Season)
                .HasMaxLength(20);

            Property(e => e.MatrClass);

           Property(e => e.MatrCode)
                .HasMaxLength(50);

           Property(e => e.Color)
                .HasMaxLength(50);

           Property(e => e.Size)
                .HasMaxLength(10);

           Property(e => e.Unit)
                .HasMaxLength(10);

            Property(e => e.ReqQty);

            Property(e => e.RatioQty);
        }
    }

}
