using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class POGenn_CountryLeadTimeModelConfig : EntityTypeConfiguration<POGenn_CountryLeadTimeModel>
    {
        public POGenn_CountryLeadTimeModelConfig()
        {
            ToTable("POGenn_Master_CountryLeadTimeFB");

            HasKey(e => e.CountryCode); // ใช้ CountryCode เป็นคีย์หลัก

            Property(e => e.CountryName)
                .IsRequired()
                .HasMaxLength(100);

            Property(e => e.TransitDays)
                .IsOptional();

            Property(e => e.CreateBy)
                .HasMaxLength(50);

            Property(e => e.CreateDate)
                .HasColumnType("datetime");

            Property(e => e.LastUpdate)
                .HasColumnType("datetime");

            Property(e => e.UpdateBy)
                .HasMaxLength(50);

            Property(e => e.IsActive);

            Property(e => e.CompanyCode)
                .HasMaxLength(10);

            Property(e => e.ETDDay);
               
        }
    }
}
