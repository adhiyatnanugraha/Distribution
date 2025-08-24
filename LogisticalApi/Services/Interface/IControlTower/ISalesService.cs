using LogisticalApi.Dtos;

namespace LogisticalApi.Services.Interface.IControlTower
{
    public interface ISalesService
    {
        Task<List<SalesCTDTO>> GetSales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        Task<List<SalesCTDTO>> GetSalesOrg(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        Task<HistoryDevelopmentDto> GetHistoryDevelopmentBySales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesStaffName, string countryCode , string currencyCode);
        Task<HistoryDevelopmentDto> GetHistoryDevelopmentBySalesOrg(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesOrgName, string countryCode , string currencyCode);
        Task<OverallSalesDto> GetOverallSales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        Task<OverallSalesDto> GetOverallSalesOrg(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        Task<HistorySplitDto> GetHistorySplitBySalesStaff(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesStaffName, string countryCode, string currencyCode);
        Task<HistorySplitDto> GetHistorySplitBySalesOrg(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesOrgName, string countryCode, string currencyCode);



    }
}
