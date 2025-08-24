using System.Reflection.Metadata;
using LogisticalApi.Dtos;

namespace LogisticalApi.Services.Interface.IControlTower
{
    public interface IControlTowerFinanceService
    {
        Task<object> GetOutstandingInvoices(ControlTowerFilterDto? controlTowerFilter,PerformanceFilterDto performanceFilter,string dateSource,string countryCode,string currency);
        Task<object> GetProfitAndLoss(ControlTowerFilterDto? controlTowerFilter,PerformanceFilterDto performanceFilter,string countryCode,string currency);
        Task<object> GetCreditLimit(ControlTowerFilterDto? controlTowerFilter,PerformanceFilterDto performanceFilter,string countryCode,string currency);
        Task<object> GetAvgMonthly(ControlTowerFilterDto? controlTowerFilter,PerformanceFilterDto performanceFilter,string countryCode,string currency);
        Task<object> GetHistoryDevelopment(ControlTowerFilterDto? controlTowerFilter,PerformanceFilterDto performanceFilter,string countryCode,string currency,string searchKey);
        Task<object> GetHistorySplit(ControlTowerFilterDto? controlTowerFilter,PerformanceFilterDto performanceFilter,string countryCode,string currency,string searchKey);
        
    }
}
