using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class View_GenPO_SuppLeadTime_DisplayModelConfig : EntityTypeConfiguration<View_GenPO_SuppLeadTime_DisplayModel>
    {
        public View_GenPO_SuppLeadTime_DisplayModelConfig()
        {
            ToTable("View_GenPO_SuppLeadTime_Display");

            // ✅ Composite Key
            HasKey(e => new { e.SupplierCode, e.MatrClass, e.MatrCode, e.Season });

            Property(e => e.CountryName);
            Property(e => e.CountryCode);
            Property(e => e.SupplierCode);
            Property(e => e.SupplierName);
            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
            Property(e => e.Season);
            Property(e => e.LT_FabricDays);
            Property(e => e.TransitDays);
            Property(e => e.ClearanceDays);
            Property(e => e.RatioDays);
            Property(e => e.TotalLeadTime);
            Property(e => e.IsActive);
            Property(e => e.CreateBy);
            Property(e => e.UpdateBy);
            Property(e => e.CreateDate).HasColumnType("datetime");
            Property(e => e.LastUpdate).HasColumnType("datetime");
            Property(e => e.CompanyCode);
            Property(e => e.ETDDay);
        }
    }
}
