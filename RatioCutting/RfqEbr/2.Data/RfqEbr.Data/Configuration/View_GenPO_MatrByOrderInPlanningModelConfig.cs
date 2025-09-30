using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class View_GenPO_MatrByOrderInPlanningModelConfig : EntityTypeConfiguration<View_GenPO_MatrByOrderInPlanningModel>
    {
        public View_GenPO_MatrByOrderInPlanningModelConfig()
        {
            //ToTable("View_GenPO_MatrByOrderInPlanning");
            ToTable("View_GenPO_MatrByOrderInPlanningNew");
            //HasKey(e => e.Id);


            HasKey(e => new { e.OrderNo, e.MatrClass, e.MatrCode, e.Color, e.Size });

            //HasKey(e => e.Id);


            Property(e => e.OrderNo);
            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
            Property(e => e.Color);
            Property(e => e.Style);
            Property(e => e.Size);
            Property(e => e.QtyUnit);
            Property(e => e.Style);
            Property(e => e.AlcOrder).HasPrecision(12, 4); 
            Property(e => e.PurQty).HasPrecision(12, 4);
            Property(e => e.ReqQty).HasPrecision(12, 4);


            


            //Property(e => e.CompanyCode);




        }
    }
}
