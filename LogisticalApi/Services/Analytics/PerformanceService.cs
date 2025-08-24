using LogisticalApi.Dtos;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.IAnalytics;

namespace LogisticalApi.Services.Analytics
{
    public class PerformanceService : IPerformanceService
    {
        private readonly IMDbUniversalShipmentsRepository _universalShipmentRepository;

        public PerformanceService(IMDbUniversalShipmentsRepository universalShipmentRepository)
        {
            _universalShipmentRepository = universalShipmentRepository;
        }

        public async Task<object> ListShipmentTransitInfo(PerformanceFilterDto performanceFilter)
        { 
            return await _universalShipmentRepository.GetTotalShipmentTransitTime(performanceFilter);
        }

        public async Task<object> MonthlyDelayedShipment(PerformanceFilterDto performanceFilter)
        {
            return await _universalShipmentRepository.GetMonthlyDelayedShipment(performanceFilter);
        }

        public async Task<object> MonthlyTotalCost(PerformanceFilterDto performanceFilter, string currency)
        {
            return await _universalShipmentRepository.GetMonthlyTotalCost(performanceFilter, currency);
        }

        public async Task<object> PortCharges(PerformanceFilterDto performanceFilter, string currency)
        {
            return await _universalShipmentRepository.GetPortCharges(performanceFilter, currency);
        }

        public async Task<object> ShipmentPerformanceByPorts(PerformanceFilterDto performanceFilter)
        {

            return await _universalShipmentRepository.GetPortsGroup(performanceFilter);
        }

        public async Task<object> ShipmentPerformanceByRoutes(PerformanceFilterDto performanceFilter)
        {

            return await _universalShipmentRepository.GetRoutesGroup(performanceFilter);
        }

        public async Task<object> ShipmentPerformanceStatus(PerformanceFilterDto performanceFilter)
        {
            return await _universalShipmentRepository.GetShipmentPerformanceStatus(performanceFilter);
        }

        public async Task<object> ShipmentTransitRecordedByModes(PerformanceFilterDto performanceFilter)
        {
            return await _universalShipmentRepository.GetShipmentTransitRecordedByModes(performanceFilter);
        }

        public async Task<object> ShipmentTransitTimeByPorts(PerformanceFilterDto performanceFilter)
        {
            return await _universalShipmentRepository.GetShipmentTransitTimeByPorts(performanceFilter);
        }

        public async Task<object> ShipmentTransitTimeByRoutes(PerformanceFilterDto performanceFilter)
        {
            return await _universalShipmentRepository.GetShipmentTransitTimeByRoutes(performanceFilter);
        }

        public async Task<object> TotalCostByModes(PerformanceFilterDto performanceFilter, string currencyCode)
        {
            return await _universalShipmentRepository.GetTotalCostByModes(performanceFilter, currencyCode);
        }

        public async Task<object> TotalCostByPorts(PerformanceFilterDto performanceFilter, string currency)
        {
            return await _universalShipmentRepository.GetTotalCostByPort(performanceFilter, currency);
        }
        public async Task<object> TotalCostByRoutes(PerformanceFilterDto performanceFilter, string currency)
        {
            return await _universalShipmentRepository.GetTotalCostByRoute(performanceFilter, currency);
        }

        public async Task<object> TotalShipmentTransitTime(PerformanceFilterDto performanceFilter)
        {
            return await _universalShipmentRepository.GetTotalShipmentTransitTime(performanceFilter);
        }

        public async Task<object> GetPortRouteCountDayRange(PerformanceFilterDto performanceFilter)
        {
            return await _universalShipmentRepository.GetPortRouteCountDayRange(performanceFilter);
        }

        public async Task<object> GetTransitTimeRouteGroup(PerformanceFilterDto performanceFilter)
        {
            return await _universalShipmentRepository.GetTransitTimeRouteGroup(performanceFilter);
        }
    }
}
