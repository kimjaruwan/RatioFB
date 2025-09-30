using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class MatrInPlanningNoModelConfig : EntityTypeConfiguration<MatrInPlanningNoModel>
    {
        public MatrInPlanningNoModelConfig()
        {
            //ToTable("View_GenPO_MatrByOrderInPlanning");
            ToTable("View_GenPO_MatrBySuppInPlannings");

            HasKey(e => new { e.PlanningNo, e.SupplierCode, e.MatrClass, e.MatrCode, e.Color, e.Size });

            //HasKey(e => e.Id);

            //Property(e => e.Id);
            Property(e => e.PlanningNo);
            Property(e => e.SupplierCode);
            Property(e => e.SupplierName);
            //Property(e => e.OrderNo);
            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
            Property(e => e.Color);
            Property(e => e.Size);

            Property(e => e.Description);
            Property(e => e.Specification);
            Property(e => e.QtyUnit);
            Property(e => e.Currency);
            Property(e => e.MinReqQty)
                .HasPrecision(12, 4);
            Property(e => e.MasterPrice)
                .HasPrecision(12, 4);
            Property(e => e.ReqQty)
                .HasPrecision(12, 4);
            Property(e => e.RatioFB)
                .HasPrecision(12, 4);
            Property(e => e.PercentLoss)
                .HasPrecision(12, 4);
            Property(e => e.AddMatrLoss)
                .HasPrecision(12, 4);
            Property(e => e.PurQty)
                .HasPrecision(12, 4);
            Property(e => e.StkQty)
                .HasPrecision(12, 4);
            Property(e => e.FreeQty)
                .HasPrecision(12, 4);
            Property(e => e.PoQty)
                .HasPrecision(12, 4);
            Property(e => e.PONo);
            Property(e => e.AlcOrder);

            //เพิ่ม
            Property(e => e.GroupSize);
            Property(e => e.SizeSortId);

        }
    }
}
