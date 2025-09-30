using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class View_GenPO_NonSuppModelConfig : EntityTypeConfiguration<View_GenPO_NonSuppModel>

    {
        public View_GenPO_NonSuppModelConfig()
        {
            ToTable("View_GenPO_NonSupp");

            HasKey(e => e.Id);

            Property(e => e.PlanningNo);
            Property(e => e.OrderNo);
            Property(e => e.Shipdate).HasColumnType("datetime");
            Property(e => e.Shipdest);
            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
           

            

        }

    }
}
