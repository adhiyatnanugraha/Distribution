using LogisticalApi.Dtos;

namespace LogisticalApi.Services.Interface.IControlTower
{
    public interface IOverviewService
    {
        Task<Object> GetRelatedKeyFigure(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        Task<Object> GetCustomer(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter,string countryCode,string currency);
        Task<Object> GetBranch(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter,string countryCode,string currency);
        Task<Object> GetAgent(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter,string countryCode,string currency);
        Task<Object> GetHistoryDevelopmentByCustomer(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter
        ,string countryCode, string customerName,string currency);
        Task<Object> GetHistoryDevelopmentByBranch(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter
        ,string countryCode, string branchName,string currency);
        Task<Object> GetHistoryDevelopmentByAgent(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter
        ,string countryCode, string agentName,string currency);

        Task<Object> GetCustHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter
        ,string countryCode,string custName,string currency);
        Task<Object> GetAgentHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter
        ,string countryCode,string agentName,string currency);
        Task<Object> GetBranchHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter
        ,string countryCode,string branchName,string currency);

    }
}
