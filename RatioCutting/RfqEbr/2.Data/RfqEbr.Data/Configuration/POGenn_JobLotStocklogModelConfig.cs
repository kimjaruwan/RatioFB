using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace RfqEbr.Data.Configuration
{
    public class POGenn_JobLotStocklogModelConfig : EntityTypeConfiguration<POGenn_JobLotStocklogModel>
    {

        public POGenn_JobLotStocklogModelConfig() {

            ToTable("POGenn_JobLotStock_log");

            HasKey(t => t.Id);
            Property(t => t.LotNo).HasMaxLength(100).IsRequired();
            Property(t => t.LotRef).HasMaxLength(200);
            Property(t => t.LotRemark).HasMaxLength(510);
            Property(t => t.BinNumber).HasMaxLength(100);
            Property(t => t.Warehouse).HasMaxLength(100);
            Property(t => t.OrderNo).HasMaxLength(100);
            Property(t => t.Style).HasMaxLength(100);
            Property(t => t.MatrClass).HasMaxLength(40);
            Property(t => t.MatrCode).HasMaxLength(100);
            Property(t => t.Color).HasMaxLength(100);
            Property(t => t.Size).HasMaxLength(40);
            Property(t => t.OrderAlcQty).HasPrecision(12, 4);
            Property(t => t.QtyUnit).HasMaxLength(20);
            Property(t => t.CompanyCode).HasMaxLength(20);
            Property(t => t.LastUpdate).IsOptional();

        }
    }
}
