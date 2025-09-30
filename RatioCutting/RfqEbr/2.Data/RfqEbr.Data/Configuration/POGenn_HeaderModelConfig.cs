using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class POGenn_HeaderModelConfig : EntityTypeConfiguration<POGenn_HeaderModel>
    {
        public POGenn_HeaderModelConfig()
        {
            //ToTable("POGenn_Header");
            ToTable("POMatr_Main");
            HasKey(e => e.PONo);

            Property(e => e.PlanningNo);
            Property(e => e.RequestType);
            Property(e => e.PODate).HasColumnType("date");
            Property(e => e.CompanyCode);
            Property(e => e.TypePO);
            Property(e => e.TypeImport);
            Property(e => e.CustCode);
            Property(e => e.SuppCode);
            Property(e => e.SuppContact);
            Property(e => e.Season);
            Property(e => e.PaymentTerm);
            Property(e => e.CreditDay);
            Property(e => e.PriceTerm);
            Property(e => e.PaymentDetail);
            Property(e => e.Currency);
            Property(e => e.ShipBy);
            Property(e => e.DateCFYPT).HasColumnType("date");
            Property(e => e.ETDDate).HasColumnType("date");
            Property(e => e.ETADate).HasColumnType("date");
            Property(e => e.FinalETADate).HasColumnType("date");
            Property(e => e.ExFacDate).HasColumnType("date");
            Property(e => e.ETAYptDate).HasColumnType("date");
            Property(e => e.Amount).HasPrecision(18, 2);
            Property(e => e.CreateBy);
            //Property(e => e.GennCreateDate).HasColumnType("datetime");
            Property(e => e.EditBy);
            Property(e => e.EditDate).HasColumnType("datetime");
            Property(e => e.ShippingForm);
            Property(e => e.ShipTo);
            Property(e => e.PurchaseType);
            Property(e => e.StatusGenn);
            Property(e => e.YPTStatus);


            Property(e => e.YPTPODepartment);
            Property(e => e.CreateDate).HasColumnType("datetime");
           

            //Property(e => e.Cancel);
        }
    }

}
