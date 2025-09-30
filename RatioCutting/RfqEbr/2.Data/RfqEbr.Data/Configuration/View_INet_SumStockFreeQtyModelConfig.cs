using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class View_INet_SumStockFreeQtyModelConfig : EntityTypeConfiguration<View_INet_SumStockFreeQtyModel>
    {
        public View_INet_SumStockFreeQtyModelConfig()
        {
            ToTable("INet_SumStockFreeQty"); 

            HasKey(t => new { t.LotID, t.LotNo });

            Property(e => e.LotID);
            Property(e => e.LotNo);
            Property(e => e.Warehouse);
            Property(e => e.MatrClass);
            Property(e => e.MatrCode);
            Property(e => e.Color);
            Property(e => e.Sizx);
            Property(e => e.StkQty).HasPrecision(12, 4);
            Property(e => e.StkAlcQty).HasPrecision(12, 4);
            Property(e => e.StkFreeQty).HasPrecision(12, 4);
            Property(e => e.QtyUnit);
        }
    }
}
