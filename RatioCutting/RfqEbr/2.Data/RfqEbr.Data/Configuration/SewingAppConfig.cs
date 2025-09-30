using System.Data.Entity.ModelConfiguration;
using System.ComponentModel.DataAnnotations.Schema;
using RfqEbr.Models.Table;
using System.Reflection;

namespace RfqEbr.Data.Configuration
{

    public class SewingAppConfig : EntityTypeConfiguration<SewingApp>
    {

        public SewingAppConfig()
        {
            ToTable("AI_MasterSewingPlanCloneNew");
            HasKey(e => e.Id);
            Property(e => e.Line).HasMaxLength(50);
            Property(e => e.OrderNo).HasMaxLength(50).IsRequired();
            Property(e => e.Color).HasMaxLength(200);
            Property(e => e.TypeName);
            Property(e => e.Style).HasMaxLength(100);
            Property(e => e.ProgramCode).HasMaxLength(100);
            Property(e => e.ShipDest).HasMaxLength(100);
            Property(e => e.Customer).HasMaxLength(100);
            Property(e => e.Season).HasMaxLength(50);
            Property(e => e.ManPower);
            Property(e => e.SAM);
            Property(e => e.SewStart).HasColumnType("datetime");
            Property(e => e.SewAssembly).HasColumnType("datetime");
            Property(e => e.SewFinish).HasColumnType("datetime");
            Property(e => e.ShipDate);
            Property(e => e.ProdCfm);
            Property(e => e.PSRDate);
            Property(e => e.SewDays);
            Property(e => e.LateDays);
            Property(e => e.PSRLates);
            Property(e => e.Qty);
            Property(e => e.Cut);
            Property(e => e.Emboss);
            Property(e => e.EMB);
            Property(e => e.QPrint);
            Property(e => e.Heat);
            Property(e => e.PRPad);
            Property(e => e.Fusing);
            Property(e => e.Bonding);
            Property(e => e.LaserCut);
            Property(e => e.Match);
            Property(e => e.Out);
            Property(e => e.Sew);
            Property(e => e.Qc);
            Property(e => e.BLQty);
            Property(e => e.BLCut);
            Property(e => e.BLEmboss);
            Property(e => e.BLEMB);
            Property(e => e.BLPrint);
            Property(e => e.BLHeat);
            Property(e => e.BLPRPad);
            Property(e => e.BLFusing);
            Property(e => e.BLBonding);
            Property(e => e.BLLaserCut);
            Property(e => e.BLMatch);
            Property(e => e.BLOut);
            Property(e => e.BLSew);
            Property(e => e.BLQc);
            // Boolean
            Property(e => e.FabricReady);
            Property(e => e.UpReady);
            Property(e => e.DownReady);
            Property(e => e.PrintReady);
            Property(e => e.PackReady);
            Property(e => e.FabricClone);
            Property(e => e.UpClone);
            Property(e => e.DownClone);
            Property(e => e.PrintClone);
            Property(e => e.PackClone);

            Property(e => e.PlanningNo);
            Property(e => e.PurchaseStatus);
            Property(e => e.CutDate).HasColumnType("datetime");
            Property(e => e.SewDate).HasColumnType("datetime");

            Property(e => e.Decoration);
            Property(e => e.Remark);
            Property(e => e.DueDateRemark);
            Property(e => e.Status);
            Property(e => e.CloneId);
            Property(e => e.CreateDate);
        }
    }
}















