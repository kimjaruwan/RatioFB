using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class POGenn_Master_SupplierLeadTimeFBModelConfig : EntityTypeConfiguration<POGenn_Master_SupplierLeadTimeFBModel>
    {
        public POGenn_Master_SupplierLeadTimeFBModelConfig()
        {
            ToTable("POGenn_Master_SupplierLeadTimeFB");

            HasKey(e => new { e.SupplierCode, e.MatrClass, e.MatrCode, e.Season }); // Composite Key

            Property(e => e.SupplierCode);
            Property(e => e.SupplierName);
            Property(e => e.CountryCode);
            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
            Property(e => e.Season);
            Property(e => e.Remarks);
            Property(e => e.CreateBy);
            Property(e => e.UpdateBy);
            Property(e => e.CompanyCode);

            Property(e => e.CreateDate).HasColumnType("datetime");
            Property(e => e.LastUpdate).HasColumnType("datetime");
        }
    }
}
