using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.IControlTower;

namespace LogisticalApi.Services.ControlTower
{
    public class OverviewService : IOverviewService
    {
        private readonly IMDbUniversalShipmentsRepository _universalShipmentRepository;
        public OverviewService(IMDbUniversalShipmentsRepository universalShipmentRepository)
        {
            _universalShipmentRepository = universalShipmentRepository;
        }


        public async Task<object> GetRelatedKeyFigure(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetRelatedKeyFigure(controlTowerFilter, performanceFilter, countryCode, currencyCode);
        }
        public async Task<object> GetCustomer(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode,string currency)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetCustomer(controlTowerFilter,
                                                                dateType,
                                                                countryCode,
                                                                performanceFilter.StartDate,
                                                                performanceFilter.EndDate,
                                                                currency);
        }

        public async Task<object> GetBranch(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode,string currency)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetBranch(controlTowerFilter,
                                                                 dateType,
                                                                 countryCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,currency);
        }

        public async Task<object> GetAgent(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currency)
        {
            DateType dateType = DateType.Arrival;

            if(!string.IsNullOrEmpty (performanceFilter.ShipmentDateBy) 
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetAgent(controlTowerFilter,
                                                                dateType,
                                                                countryCode,
                                                                performanceFilter.StartDate,
                                                                performanceFilter.EndDate,
                                                                currency);
        }

        public async Task<object> GetHistoryDevelopmentByCustomer(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter,
         string countryCode, string customerName,string currency)
        {
             DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetCustHistoryDev(controlTowerFilter,
                                                                 dateType,
                                                                 countryCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,
                                                                 customerName,currency);
        }

        public async Task<object> GetHistoryDevelopmentByBranch(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, 
        string countryCode, string branch,string currency)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetBranchHistoryDev(controlTowerFilter,
                                                                 dateType,
                                                                 countryCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,
                                                                 branch,currency);
        }

        public async Task<object> GetHistoryDevelopmentByAgent(ControlTowerFilterDto? controlTowerFilter, 
        PerformanceFilterDto performanceFilter, string countryCode, string agentName,string currency)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetAgentHistoryDev(controlTowerFilter,
                                                                 dateType,
                                                                 countryCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,
                                                                 agentName,currency);
        }

        public async Task<object> GetAgentHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string agentName,string currency)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetAgentHistorySplit(controlTowerFilter,
                                                                 dateType,
                                                                 countryCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,agentName,currency);
        }

        public async Task<object> GetBranchHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter,
         string countryCode, string branch,string currency)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetBranchHistorySplit(controlTowerFilter,
                                                                 dateType,                                                                 
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,branch,countryCode,currency);
        }

        public async Task<object> GetCustHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter,
         string countryCode, string custName,string currency)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetCustHistorySplit(controlTowerFilter,
                                                                 dateType,                                                                 
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,custName,countryCode, currency);
        }
    }
}
