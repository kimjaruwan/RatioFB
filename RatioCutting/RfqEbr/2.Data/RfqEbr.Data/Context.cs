using RfqEbr.Data.Configuration;
using RfqEbr.Data.Core;
using RfqEbr.Data.POConfig;
using RfqEbr.Models;
using RfqEbr.Models.PO;
using RfqEbr.Models.RatioFabric;
using RfqEbr.Models.Table;
using System.Data.Entity;
using System.Security.Cryptography.X509Certificates;
using System.Xml;



namespace RfqEbr.Data
{
    public class Context : ContextCore
    {
        public Context()
        {
        }

  
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new AuthorizeSystemMasterConfiguration());
            modelBuilder.Configurations.Add(new YMTGUserConfiguration());

            modelBuilder.Configurations.Add(new SewingAppConfig());
            //PO
            modelBuilder.Configurations.Add(new PlanningRequestModelConfig());
            modelBuilder.Configurations.Add(new MatrInPlanningNoModelConfig());
            modelBuilder.Configurations.Add(new OrderInPlanningNoModelConfig());
            modelBuilder.Configurations.Add(new SuppInPlanningModelConfig());

            modelBuilder.Configurations.Add(new POGenn_HeaderModelConfig());
            modelBuilder.Configurations.Add(new POGenn_DetailModelConfig());


            modelBuilder.Configurations.Add(new POGenn_Header_logModelConfig());
            modelBuilder.Configurations.Add(new POGenn_Detail_logModelConfig());

            modelBuilder.Configurations.Add(new View_GenPO_NonSuppModelConfig());

            modelBuilder.Configurations.Add(new View_GenPO_MartListMRPStatusModelConfig());

            modelBuilder.Configurations.Add(new View_GenPO_CheckCfmSameSuppModelConfig());

            modelBuilder.Configurations.Add(new PoGenn_RatioConfig());

            modelBuilder.Configurations.Add(new VPOGenn_RatioConfig());

            modelBuilder.Configurations.Add(new POGenn_AllocationDetail_logModelConfig());

            modelBuilder.Configurations.Add(new View_GenPO_MatrByOrderInPlanningModelConfig());
            modelBuilder.Configurations.Add(new POGenn_TemplatePOConfig());
            modelBuilder.Configurations.Add(new POGenn_JobLotStocklogModelConfig());
            modelBuilder.Configurations.Add(new PoGenn_MatrInPlanningStatusConfig());
            modelBuilder.Configurations.Add(new POGenn_TemplateJobLotConfig());

            modelBuilder.Configurations.Add(new POGenn_CountryLeadTimeModelConfig());

            modelBuilder.Configurations.Add(new View_GenPO_SuppLeadTime_DisplayModelConfig());

            modelBuilder.Configurations.Add(new View_GenPO_ForSuppLeadTimeModelConfig());
            modelBuilder.Configurations.Add(new POGenn_Master_SupplierLeadTimeFBModelConfig());
            modelBuilder.Configurations.Add(new View_INet_SumStockFreeQtyModelConfig());
            modelBuilder.Configurations.Add(new POGenn_BotTriggerQueueConfig());

            //RatioFabric
            modelBuilder.Configurations.Add(new View_RatioFabricColorDetailModelConfig());

            modelBuilder.Configurations.Add(new View_RatioFabricQtyDetailModelConfig());

            modelBuilder.Configurations.Add(new View_RatioFabricHeaderInfoModelConfig());


        }

        public DbSet<AuthorizeSystemMaster> AuthorizeSystemMasters { get; set; }



        public DbSet<SewingApp> SewingApps { get; set; }

        //PO
        public DbSet<PlanningRequestModel> PlanningRequestModels { get; set; }
        public DbSet<MatrInPlanningNoModel> MatrInPlanningNoModels { get; set; }
        public DbSet<OrderInPlanningNoModel> OrderInPlanningNoModels { get; set; }

        public DbSet<SuppInPlanningModel> SuppInPlanningModels { get; set; }

        public DbSet<POGenn_HeaderModel> POGenn_HeaderModels { get; set; }

        public DbSet<POGenn_DetailModel> POGenn_DetailModels { get; set; }

        public DbSet<POGenn_Header_logModel> POGenn_Header_logModels { get; set; }

        public DbSet<POGenn_Detail_logModel> POGenn_Detail_logModels { get; set; }

        public DbSet<View_GenPO_NonSuppModel> View_GenPO_NonSuppModels { get; set; }

        public DbSet<View_GenPO_MartListMRPStatusModel> View_GenPO_MartListMRPStatusModels { get; set; }

        public DbSet<View_GenPO_CheckCfmSameSuppModel> View_GenPO_CheckCfmSameSuppModels { get; set; }

        public DbSet<PoGenn_Ratio> PoGenn_Ratios { get; set; }

        public DbSet<VPOGenn_Ratio> VPOGenn_Ratios { get; set; }

        public DbSet<POGenn_AllocationDetail_logModel> POGenn_AllocationDetail_logModels { get; set; }

        public DbSet<View_GenPO_MatrByOrderInPlanningModel> View_GenPO_MatrByOrderInPlanningModels { get; set; }
        public DbSet<POGenn_TemplatePO> POGenn_TemplatePOs { get; set; }
        public DbSet<POGenn_JobLotStocklogModel> POGenn_JobLotStocklogModels { get; set; }
        public DbSet<PoGenn_MatrInPlanningStatus> PoGenn_MatrInPlanningStatuss { get; set; }
        public DbSet<POGenn_TemplateJobLot> POGenn_TemplateJobLots { get; set; }

        public DbSet<POGenn_CountryLeadTimeModel> POGenn_CountryLeadTimeModels { get; set; }

        public DbSet<View_GenPO_SuppLeadTime_DisplayModel> View_GenPO_SuppLeadTime_DisplayModels { get; set; }

        public DbSet<View_GenPO_ForSuppLeadTimeModel> View_GenPO_ForSuppLeadTimeModels { get; set; }

        public DbSet<POGenn_Master_SupplierLeadTimeFBModel> POGenn_Master_SupplierLeadTimeFBModels { get; set; }


        public DbSet<View_INet_SumStockFreeQtyModel> View_INet_SumStockFreeQtyModels { get; set; }

        public DbSet<POGenn_BotTriggerQueue> POGenn_BotTriggerQueues { get; set; }

        //RatioFabric

        public DbSet<View_RatioFabricColorDetailModel> View_RatioFabricColorDetailModels { get; set; }
        public DbSet<View_RatioFabricQtyDetailModel> View_RatioFabricQtyDetailModels { get; set; }

        public DbSet<View_RatioFabricHeaderInfoModel> View_RatioFabricHeaderInfoModels { get; set; }

    }

}