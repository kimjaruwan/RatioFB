

using RfqEbr.Data.Contracts.Core;
using RfqEbr.Data.Contracts.Repository;
using RfqEbr.Models;

using RfqEbr.Models.Table;
using RfqEbr.Models.PO;
using RfqEbr.Models.RatioFabric;

namespace RfqEbr.Data.Contracts
{
    /// <summary>
    /// Interface for the "Unit of Work"
    /// </summary>
    public interface IUnitOfWork : IUnitOfWorkCore
    {
        IAuthorizeSystemMasterRepository AuthorizeSystemMasterRepo { get; }
        IRfqItemRepository RfqItemRepo { get; }
        IRfqDocumentRepository RfqDocumentRepo { get; }

        //Custom
        ICustomRepository Custom { get; }
        //YMTG
        IRepository<YMTGUser> YMTGUsers { get; }

        IRepository<AuthUser> AuthUsers { get; }

        IRepository<SewingApp> SewingApps { get; }

        //PO
        IRepository<PlanningRequestModel> PlanningRequestModels { get; }
        IRepository<MatrInPlanningNoModel> MatrInPlanningNoModels { get; }

        IRepository<OrderInPlanningNoModel> OrderInPlanningNoModels { get; }

        IRepository<SuppInPlanningModel> SuppInPlanningModels { get; }

        IRepository<POGenn_HeaderModel> POGenn_HeaderModels { get; }

        IRepository<POGenn_DetailModel> POGenn_DetailModels { get; }


        IRepository<POGenn_Header_logModel> POGenn_Header_logModels { get; }

        IRepository<POGenn_Detail_logModel> POGenn_Detail_logModels { get; }

        IRepository<View_GenPO_NonSuppModel> View_GenPO_NonSuppModels { get; }


        IRepository<View_GenPO_MartListMRPStatusModel> View_GenPO_MartListMRPStatusModels { get; }

        IRepository<View_GenPO_CheckCfmSameSuppModel> View_GenPO_CheckCfmSameSuppModels { get; }

        IRepository<PoGenn_Ratio> PoGenn_Ratios { get; }
        IRepository<VPOGenn_Ratio> VPOGenn_Ratios { get; }

        IRepository<POGenn_AllocationDetail_logModel> POGenn_AllocationDetail_logModels { get; }
        IRepository<View_GenPO_MatrByOrderInPlanningModel> View_GenPO_MatrByOrderInPlanningModels { get; }

        IRepository<POGenn_TemplatePO> POGenn_TemplatePOs { get; }


        IRepository<POGenn_JobLotStocklogModel> POGenn_JobLotStocklogModels { get; }

        IRepository<PoGenn_MatrInPlanningStatus> PoGenn_MatrInPlanningStatuss { get; }
        IRepository<POGenn_TemplateJobLot> POGenn_TemplateJobLots { get; }

        IRepository<POGenn_CountryLeadTimeModel> POGenn_CountryLeadTimeModels { get; }


        IRepository<View_GenPO_SuppLeadTime_DisplayModel> View_GenPO_SuppLeadTime_DisplayModels { get; }

        IRepository<View_GenPO_ForSuppLeadTimeModel> View_GenPO_ForSuppLeadTimeModels { get; }

        IRepository<POGenn_Master_SupplierLeadTimeFBModel> POGenn_Master_SupplierLeadTimeFBModels { get; }


        IRepository<View_INet_SumStockFreeQtyModel> View_INet_SumStockFreeQtyModels { get; }


        IRepository<POGenn_BotTriggerQueue> POGenn_BotTriggerQueues { get; }

        //RatioFabric
        IRepository<View_RatioFabricColorDetailModel> View_RatioFabricColorDetailModels { get; }

        IRepository<View_RatioFabricQtyDetailModel> View_RatioFabricQtyDetailModels { get; }

        IRepository<View_RatioFabricHeaderInfoModel> View_RatioFabricHeaderInfoModels { get; }
    }


}