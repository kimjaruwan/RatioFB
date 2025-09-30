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
    public class POGenn_Header_logModelConfig : EntityTypeConfiguration<POGenn_Header_logModel>
    {

        public POGenn_Header_logModelConfig() {

            ToTable("POGenn_Header_log");

            HasKey(e => e.PONo);

            Property(e => e.PlanningNo);
            Property(e => e.RequestType);
            //Property(e => e.PONo);
            //Property(e => e.CheckDueNo).HasColumnType("int");
            //Property(e => e.GroupNo).HasColumnType("int");
            Property(e => e.PODate).HasColumnType("datetime");
            Property(e => e.DateCFYPT).HasColumnType("datetime");
            Property(e => e.CompanyCode);
            Property(e => e.TypePO);
            //Property(e => e.TypePOLink).HasColumnType("nvarchar(10)");
            Property(e => e.TypeImport);
            Property(e => e.CustCode);
            Property(e => e.SuppCode);
            Property(e => e.SuppContact);
            Property(e => e.Season);
            Property(e => e.PaymentTerm);
            Property(e => e.CreditDay).HasColumnType("int");
            Property(e => e.PriceTerm);
            Property(e => e.PaymentDetail);
            Property(e => e.Currency);
            //Property(e => e.ExchangeRate).HasColumnType("float");
            //Property(e => e.RateToTHB).HasColumnType("float");
            Property(e => e.ShipBy);
            Property(e => e.ETDDate).HasColumnType("datetime");
            Property(e => e.ETADate).HasColumnType("datetime");
            Property(e => e.FinalETADate).HasColumnType("datetime");
            Property(e => e.ExFacDate).HasColumnType("datetime");
            Property(e => e.ETAYptDate).HasColumnType("datetime");
            //Property(e => e.Vatrate).HasColumnType("int");
            //Property(e => e.Amount).HasColumnType("float");
            //Property(e => e.AmountNoVat).HasColumnType("float");
            //Property(e => e.AmountTotal).HasColumnType("float");
            //Property(e => e.TotalVat).HasColumnType("float");
            //Property(e => e.TotalChange).HasColumnType("float");
            //Property(e => e.PORemark).HasColumnType("nvarchar(500)");
            //Property(e => e.InternalNote).HasColumnType("nvarchar(500)");
            Property(e => e.YPTStatus);
            //Property(e => e.ClosePO).HasColumnType("bit");
            Property(e => e.CancelPO);
            Property(e => e.CancelPOBy);
            Property(e => e.CancelPODate).HasColumnType("datetime");
            //Property(e => e.POReady).HasColumnType("bit"); 
            //Property(e => e.POReadyDate).HasColumnType("datetime");
            //Property(e => e.SentMailApprove).HasColumnType("bit");
            //Property(e => e.PendingPO).HasColumnType("bit");
            //Property(e => e.Revise).HasColumnType("int");
            Property(e => e.CreateBy);
            Property(e => e.CreateDate).HasColumnType("datetime");
            //Property(e => e.EditBy).HasColumnType("nvarchar(50)");
            //Property(e => e.EditDate).HasColumnType("datetime");
            //Property(e => e.PreviousStep).HasColumnType("int");
            //Property(e => e.CurrentStep).HasColumnType("int");
            //Property(e => e.ApproveTime).HasColumnType("int");
            //Property(e => e.ShippingForm).HasColumnType("nvarchar(50)");
            //Property(e => e.CheckDue).HasColumnType("bit");
            //Property(e => e.CheckDueFinish).HasColumnType("bit");
            //Property(e => e.CheckDueDate).HasColumnType("datetime");
            //Property(e => e.CheckDueDateFinish).HasColumnType("datetime");
            Property(e => e.ShipTo);
            //Property(e => e.CurrencyWord).HasColumnType("nvarchar(200)");
            //Property(e => e.StatusUrgent).HasColumnType("nvarchar(10)");
            //Property(e => e.POComplete).HasColumnType("bit");
            //Property(e => e.POCharge).HasColumnType("nvarchar(50)");
            Property(e => e.YPTPODepartment);
            //Property(e => e.ShowETAByAcc).HasColumnType("bit");
            Property(e => e.PurchaseType);
            Property(e => e.StatusGenn);

        }

    }
}
