using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class View_GenPO_CheckCfmSameSuppModelConfig : EntityTypeConfiguration<View_GenPO_CheckCfmSameSuppModel>
    {
        public View_GenPO_CheckCfmSameSuppModelConfig()
        {
            ToTable("View_GenPO_CheckCfmSameSupp");
            HasKey(e => e.Id);
            Property(e => e.PlanningNo);
            Property(e => e.OrderNo);
            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
            Property(e => e.MatrConfirm); // int
            Property(e => e.Cover); // int
            Property(e => e.CoverBy);
            Property(e => e.Supplier);     
            Property(e => e.CfmSameSupplier);
        }
    }
}
