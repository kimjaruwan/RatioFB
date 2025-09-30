using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class OrderInPlanningNoModelConfig : EntityTypeConfiguration<OrderInPlanningNoModel>
    {
        public OrderInPlanningNoModelConfig()
        {
            ToTable("View_GenPO_OrderInPlanningNo"); 

            //HasKey(e => e.Id);

            HasKey(e => new { e.PlanningNo, e.OrderNo });

            //Property(e => e.PlanningNo);

            //Property(e => e.OrderNo);


            Property(e => e.Shipdate).HasColumnType("datetime");


            Property(e => e.CutDate).HasColumnType("datetime");

            Property(e => e.PrintDate).HasColumnType("datetime");

            Property(e => e.SewDate).HasColumnType("datetime");


            Property(e => e.Shipdest);
                

            Property(e => e.ActualQty);

            Property(e => e.MatrCfm);
        }
    }
}
