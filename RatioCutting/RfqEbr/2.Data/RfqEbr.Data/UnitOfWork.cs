
using RfqEbr.Data.Contracts;
using RfqEbr.Data.Contracts.Core;
using RfqEbr.Data.Contracts.Repository;
using RfqEbr.Data.Core;
using RfqEbr.Data.Helpers;
using RfqEbr.Models;
using RfqEbr.Models.PO;
using RfqEbr.Models.RatioFabric;
using RfqEbr.Models.Table;

//using Architecture.Model;

namespace RfqEbr.Data
{
    public class UnitOfWork : UnitOfWorkCore, IUnitOfWork
    {
        public UnitOfWork(IRepositoryProvider repositoryProvider)
            : base(repositoryProvider)
        {
        }

 
        public IRepository<AuthorizeSystemMaster> AuthorizeSystemMasters { get { return GetStandardRepo<AuthorizeSystemMaster>(); } }


        //Table Custom
        public IAuthorizeSystemMasterRepository AuthorizeSystemMasterRepo { get { return GetRepo<IAuthorizeSystemMasterRepository>(); } }
        public IRfqDocumentRepository RfqDocumentRepo { get { return GetRepo<IRfqDocumentRepository>(); } }

        public IRfqItemRepository RfqItemRepo { get { return GetRepo<IRfqItemRepository>(); } }


        public ICustomRepository Custom { get { return GetRepo<ICustomRepository>(); } }

        //YMTG

        public IRepository<AuthUser> AuthUsers { get { return GetStandardRepo<AuthUser>(); } }
        public IRepository<YMTGUser> YMTGUsers { get { return GetStandardRepo<YMTGUser>(); } }
        public IRepository<SewingApp> SewingApps { get { return GetStandardRepo<SewingApp>(); } }

        //PO
        public IRepository<PlanningRequestModel> PlanningRequestModels { get { return GetStandardRepo<PlanningRequestModel>(); } }
        public IRepository<MatrInPlanningNoModel> MatrInPlanningNoModels { get { return GetStandardRepo<MatrInPlanningNoModel>(); } }

        public IRepository<OrderInPlanningNoModel> OrderInPlanningNoModels { get { return GetStandardRepo<OrderInPlanningNoModel>(); } }

        public IRepository<SuppInPlanningModel> SuppInPlanningModels { get { return GetStandardRepo<SuppInPlanningModel>(); } }

        public IRepository<POGenn_HeaderModel> POGenn_HeaderModels { get { return GetStandardRepo<POGenn_HeaderModel>(); } }

        public IRepository<POGenn_DetailModel> POGenn_DetailModels { get { return GetStandardRepo<POGenn_DetailModel>(); } }

        public IRepository<POGenn_Header_logModel> POGenn_Header_logModels { get { return GetStandardRepo<POGenn_Header_logModel>(); } }

        public IRepository<POGenn_Detail_logModel> POGenn_Detail_logModels { get { return GetStandardRepo<POGenn_Detail_logModel>(); } }

        public IRepository<View_GenPO_NonSuppModel> View_GenPO_NonSuppModels { get { return GetStandardRepo<View_GenPO_NonSuppModel>(); } }


        public IRepository<View_GenPO_MartListMRPStatusModel> View_GenPO_MartListMRPStatusModels { get { return GetStandardRepo<View_GenPO_MartListMRPStatusModel>(); } }

        public IRepository<View_GenPO_CheckCfmSameSuppModel> View_GenPO_CheckCfmSameSuppModels { get { return GetStandardRepo<View_GenPO_CheckCfmSameSuppModel>(); } }

        public IRepository<PoGenn_Ratio> PoGenn_Ratios { get { return GetStandardRepo<PoGenn_Ratio>(); } }
        public IRepository<VPOGenn_Ratio> VPOGenn_Ratios { get { return GetStandardRepo<VPOGenn_Ratio>(); } }

        public IRepository<POGenn_AllocationDetail_logModel> POGenn_AllocationDetail_logModels { get { return GetStandardRepo<POGenn_AllocationDetail_logModel>(); } }
        public IRepository<View_GenPO_MatrByOrderInPlanningModel> View_GenPO_MatrByOrderInPlanningModels { get { return GetStandardRepo<View_GenPO_MatrByOrderInPlanningModel>(); } }

        public IRepository<POGenn_TemplatePO> POGenn_TemplatePOs { get { return GetStandardRepo<POGenn_TemplatePO>(); } }
        public IRepository<POGenn_JobLotStocklogModel> POGenn_JobLotStocklogModels { get { return GetStandardRepo<POGenn_JobLotStocklogModel>(); } }
        public IRepository<PoGenn_MatrInPlanningStatus> PoGenn_MatrInPlanningStatuss { get { return GetStandardRepo<PoGenn_MatrInPlanningStatus>(); } }
        public IRepository<POGenn_TemplateJobLot> POGenn_TemplateJobLots { get { return GetStandardRepo<POGenn_TemplateJobLot>(); } }

        public IRepository<POGenn_CountryLeadTimeModel> POGenn_CountryLeadTimeModels { get { return GetStandardRepo<POGenn_CountryLeadTimeModel>(); } }

        public IRepository<View_GenPO_SuppLeadTime_DisplayModel> View_GenPO_SuppLeadTime_DisplayModels { get { return GetStandardRepo<View_GenPO_SuppLeadTime_DisplayModel>(); } }

        public IRepository<View_GenPO_ForSuppLeadTimeModel> View_GenPO_ForSuppLeadTimeModels { get { return GetStandardRepo<View_GenPO_ForSuppLeadTimeModel>(); } }


        public IRepository<POGenn_Master_SupplierLeadTimeFBModel> POGenn_Master_SupplierLeadTimeFBModels { get { return GetStandardRepo<POGenn_Master_SupplierLeadTimeFBModel>(); } }


        public IRepository<View_INet_SumStockFreeQtyModel> View_INet_SumStockFreeQtyModels { get { return GetStandardRepo<View_INet_SumStockFreeQtyModel>(); } }
        //POGenn_Master_SupplierLeadTimeFBModel


        public IRepository<POGenn_BotTriggerQueue> POGenn_BotTriggerQueues { get { return GetStandardRepo<POGenn_BotTriggerQueue>(); } }

        // RatioFabric

        public IRepository<View_RatioFabricColorDetailModel> View_RatioFabricColorDetailModels { get { return GetStandardRepo<View_RatioFabricColorDetailModel>(); } }

        public IRepository<View_RatioFabricQtyDetailModel> View_RatioFabricQtyDetailModels { get { return GetStandardRepo<View_RatioFabricQtyDetailModel>(); } }

        public IRepository<View_RatioFabricHeaderInfoModel> View_RatioFabricHeaderInfoModels { get { return GetStandardRepo<View_RatioFabricHeaderInfoModel>(); } }

    }
}