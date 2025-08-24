using LogisticalApi.Dtos;

namespace LogisticalApi.Services.Interface.IControlTower
{
    public interface ITradeLanesService
    {
        Task<HistoryDevelopmentDto> GetHistoryDevelopmentByCountries(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryName, string countryCode, string currencyCode);

        Task<HistoryDevelopmentDto> GetHistoryDevelopmentByPort(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string portName, string countryCode, string currencyCode);
        Task<HistoryDevelopmentDto> GetHistoryDevelopmentByLane(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string laneName, string countryCode, string currencyCode);

        Task<List<CountryCTDTO>> GetCountry(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        Task<List<PortCTDTO>> GetPort(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        Task<List<LaneCTDTO>> GetLane(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);

        Task<TradeLanesCarrierDto> GetTradeLanesCarrier(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);

        Task<HistorySplitDto> GetTradeLanesHistorySplitByCountry(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryName, string countryCode, string currencyCode);
        Task<HistorySplitDto> GetTradeLanesHistorySplitByPort(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string portName, string countryCode, string currencyCode);
        Task<HistorySplitDto> GetTradeLanesHistorySplitByLanes(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string regionName, string countryCode, string currencyCode);
        Task<TradeLanesRegionDto> GetTradeLanesRegion(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
    }
}
