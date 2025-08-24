using LogisticalApi.Dtos;

namespace LogisticalApi.Services.Interface.IAnalytics
{
    public interface IPerformanceService
    {
        Task<object> ShipmentPerformanceStatus(PerformanceFilterDto performanceFilter);
        Task<object> MonthlyDelayedShipment(PerformanceFilterDto performanceFilter);
        Task<object> ShipmentPerformanceByPorts(PerformanceFilterDto performanceFilter);
        Task<object> ShipmentPerformanceByRoutes(PerformanceFilterDto performanceFilter);
        Task<object> ListShipmentTransitInfo(PerformanceFilterDto performanceFilter);
        Task<object> ShipmentTransitRecordedByModes(PerformanceFilterDto performanceFilter);
        Task<object> TotalShipmentTransitTime(PerformanceFilterDto performanceFilter);
        Task<object> ShipmentTransitTimeByPorts(PerformanceFilterDto performanceFilter);
        Task<object> ShipmentTransitTimeByRoutes(PerformanceFilterDto performanceFilter);
        Task<object> TotalCostByModes(PerformanceFilterDto performanceFilter, string currency);
        Task<object> MonthlyTotalCost(PerformanceFilterDto performanceFilter, string currency);
        Task<object> PortCharges(PerformanceFilterDto performanceFilter, string currency);
        Task<object> TotalCostByPorts(PerformanceFilterDto performanceFilter, string currency);
        Task<object> TotalCostByRoutes(PerformanceFilterDto performanceFilter, string currency);
        Task<object> GetPortRouteCountDayRange(PerformanceFilterDto performanceFilter);
        Task<object> GetTransitTimeRouteGroup(PerformanceFilterDto performanceFilter);
    }
}
