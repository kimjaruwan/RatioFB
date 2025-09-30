using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RfqEbr.Models.PO;

namespace RfqEbr.Data.Configuration
{
    public class SuppInPlanningModelConfig : EntityTypeConfiguration<SuppInPlanningModel>
    {

        public SuppInPlanningModelConfig()
        {

            ToTable("View_GenPO_SuppInPlanning");
            HasKey(e => e.Id);
            Property(e => e.Supplier);
            Property(e => e.SupplierName);
            Property(e => e.Contact);
       
            Property(e => e.Contact);
            //PaymentTerm
            //CreditDay
            Property(e => e.PaymentTerm);
            Property(e => e.CreditDay)
                .HasColumnType("int");


            //Property(e => e.PayTerm);
            Property(e => e.PaymentDetail);
            Property(e => e.PriceTerm);
            Property(e => e.Season);
            Property(e => e.Country);
         

            Property(e => e.Currency);
            //WarehouseIN
            //TypePO
            //TypeImport

            Property(e => e.WarehouseIN);
            Property(e => e.TypePO);
            Property(e => e.TypeImport);



            Property(e => e.PlanningNo);
            Property(e => e.Factory);

         

        }
    }

   
}
