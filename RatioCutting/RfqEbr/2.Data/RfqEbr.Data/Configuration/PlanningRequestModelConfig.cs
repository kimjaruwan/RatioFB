using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.ModelConfiguration;
using RfqEbr.Models.Table;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class PlanningRequestModelConfig : EntityTypeConfiguration<PlanningRequestModel>
    {

        public PlanningRequestModelConfig() {

            ToTable("View_GenPO_PlanningNoList");
            //HasKey(e => e.Id);
            HasKey(e => new { e.PlanningNo, e.ReviseNo });


            //Property(e => e.PlanningNo);
            //Property(e => e.ReviseNo);
            Property(e => e.PlanningDate)
                   .HasColumnType("datetime");
            Property(e => e.ShipDate)
                   .HasColumnType("datetime");
            Property(e => e.ProgramCode);
            Property(e => e.Customer);
            Property(e => e.Season);
            Property(e => e.StatusPlanningNo);
            Property(e => e.CountPONo);

            //Property(e => e.PONoQty);
           
            Property(e => e.YPTPODepartment);
            

        }
    }
}
