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
    public class PoGenn_RatioConfig : EntityTypeConfiguration<PoGenn_Ratio>
    {
        public PoGenn_RatioConfig()
        {
            ToTable("MasterRatio_FBByOrder");

            HasKey(e => e.Id);

            Property(e => e.PlanningNo)
                .IsRequired()
                .HasMaxLength(20);

            Property(e => e.OrderNo)
                .IsRequired()
                .HasMaxLength(20);

            Property(e => e.MatrClass)
                .IsRequired()
                .HasMaxLength(2);

            Property(e => e.MatrCode)
                .IsRequired()
                .HasMaxLength(50);


            Property(e => e.Color)
                .IsRequired()
                .HasMaxLength(50);

            Property(e => e.ReqQty);
 

            Property(e => e.RatioQty);

            Property(e => e.Unit)
                .IsRequired()
                .HasMaxLength(10);

            Property(e => e.IsActive);


            Property(e => e.CreateDate);

            Property(e => e.CreateBy)
                .IsRequired()
                .HasMaxLength(50);
        }
    }

}
