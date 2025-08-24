using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.IControlTower;

namespace LogisticalApi.Services.ControlTower
{
    public class TradeLanesService : ITradeLanesService
    {
        private readonly IMDbUniversalShipmentsRepository _universalShipmentRepository;
        public TradeLanesService(IMDbUniversalShipmentsRepository universalShipmentRepository)
        {
            _universalShipmentRepository = universalShipmentRepository;
        }


        public async Task<HistoryDevelopmentDto> GetHistoryDevelopmentByCountries(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryName, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetCountriesHistoryDev(controlTowerFilter, 
                                                                 dateType,
                                                                 countryName,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,countryCode, currencyCode);
        }

        public async Task<HistoryDevelopmentDto> GetHistoryDevelopmentByPort(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string portName, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetPortHistoryDev(controlTowerFilter,
                                                                 dateType,
                                                                 portName,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,
                                                                 countryCode, currencyCode);
        }


        public async Task<HistoryDevelopmentDto> GetHistoryDevelopmentByLane(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string laneName, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetLaneHistoryDev(controlTowerFilter,
                                                                 dateType,
                                                                 laneName,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate, countryCode, currencyCode);
        }
        public async Task<List<CountryCTDTO>> GetCountry(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetCountry(controlTowerFilter,
                                                                 dateType,
                                                                 countryCode,
                                                                 currencyCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate);
        }

        public async Task<TradeLanesCarrierDto> GetTradeLanesCarrier(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
             DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetTradeLanesCarrier(controlTowerFilter,
                                                                 dateType,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate, countryCode, currencyCode);
        }

        public async Task<List<PortCTDTO>> GetPort(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetPort(controlTowerFilter,
                                                                 dateType,
                                                                 countryCode,
                                                                 currencyCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate);
        }

        public async Task<List<LaneCTDTO>> GetLane(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetLane(controlTowerFilter,
                                                                 dateType,
                                                                 countryCode,
                                                                 currencyCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate);
        }

        public async Task<HistorySplitDto> GetTradeLanesHistorySplitByCountry(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryName, string countryCode, string currencyCode) {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetTradeLanesHistorySplitByCountry(controlTowerFilter,
                                                                 dateType,
                                                                 countryName,
                                                                 countryCode,
                                                                 currencyCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate);
        }

        public async Task<HistorySplitDto> GetTradeLanesHistorySplitByPort(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string portName, string countryCode, string currencyCode) {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetTradeLanesHistorySplitByPort(controlTowerFilter,
                                                                 dateType,
                                                                 portName,
                                                                 countryCode,
                                                                 currencyCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate);
        }

        public async Task<HistorySplitDto> GetTradeLanesHistorySplitByLanes(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string regionName, string countryCode, string currencyCode) {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetTradeLanesHistorySplitByLanes(controlTowerFilter,
                                                                 dateType,
                                                                 regionName,
                                                                 countryCode,
                                                                 currencyCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate);
        }

        public async Task<TradeLanesRegionDto> GetTradeLanesRegion(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }
            
            // return await _universalShipmentRepository.GetTradeLanesRegion(controlTowerFilter,performanceFilter,countryCode,currencyCode);

            return await _universalShipmentRepository.GetTradeLanesRegion(controlTowerFilter,
                                                                 dateType,
                                                                 countryCode,
                                                                 currencyCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate);
        }
    }
}
