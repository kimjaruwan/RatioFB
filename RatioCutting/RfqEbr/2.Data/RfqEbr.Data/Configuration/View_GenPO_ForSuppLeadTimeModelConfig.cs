using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class View_GenPO_ForSuppLeadTimeModelConfig : EntityTypeConfiguration<View_GenPO_ForSuppLeadTimeModel>
    {
        public View_GenPO_ForSuppLeadTimeModelConfig()
        {
            ToTable("View_GenPO_ForSuppLeadTime");

            HasKey(e => new { e.SupplierCode, e.MatrClass, e.MatrCode });

            Property(e => e.SupplierCode);
            Property(e => e.SupplierName);
            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
            Property(e => e.Currency);
            
            Property(e => e.Country);

         
        }
    }
}
