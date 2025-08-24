using LogisticalApi.Dtos;

namespace LogisticalApi.Services.Interface.IControlTower
{
    public interface IControlTowerCustomerService
    {
        Task<object> GetCustomerOverallValue(ControlTowerFilterDto? controlTowerFilter,PerformanceFilterDto performanceFilter,string currency,string countryCode);
        Task<object> GetCustomerOrgHistoryValue(ControlTowerFilterDto? controlTowerFilter,PerformanceFilterDto performanceFilter,string country,string companyName,string currency);
        Task<object> GetCustomerOrgHistorySplit(ControlTowerFilterDto? controlTowerFilter,PerformanceFilterDto performanceFilter,string companyName,string countryCode,string currency);
    }
}
