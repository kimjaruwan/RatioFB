using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.RatioFabric;

namespace RfqEbr.Data.Configuration
{


    //View_RatioFabricHeaderInfoModelConfig
    public class View_RatioFabricHeaderInfoModelConfig : EntityTypeConfiguration<View_RatioFabricHeaderInfoModel>
    {
        public View_RatioFabricHeaderInfoModelConfig()
        {
            ToTable("View_RatioFabricHeaderInfo");

            HasKey(k => new { k.Factory, k.PlanningNo,k.OrderNo,k.ReviseNo }); // composite key

            Property(p => p.PlanningDate);

            Property(p => p.ProgramCode).HasMaxLength(50);
            Property(p => p.Customer).HasMaxLength(100);
            Property(p => p.Season).HasMaxLength(50);
            Property(p => p.CloseStatus).HasMaxLength(10);
            Property(p => p.PurchaseStatus).HasMaxLength(10);
            Property(p => p.PlanningStatus).HasMaxLength(10);
    
            Property(p => p.Style).HasMaxLength(100);
            Property(p => p.Division).HasMaxLength(50);
            Property(p => p.sOrderSeason).HasMaxLength(50);
            Property(p => p.sCustomer).HasMaxLength(100);

        }
    }
}
