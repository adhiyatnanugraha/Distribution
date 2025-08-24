using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.IControlTower;

namespace LogisticalApi.Services.ControlTower
{
    public class ControlTowerCustomerService : IControlTowerCustomerService
    {
        private readonly IMDbUniversalShipmentsRepository _universalShipmentRepository;
        public ControlTowerCustomerService(IMDbUniversalShipmentsRepository universalShipmentRepository)
        {
            _universalShipmentRepository = universalShipmentRepository;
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
                                                                 performanceFilter.EndDate,custName,countryCode,currency);
        }

        public async Task<object> GetCustomerOverallValue(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter,string currency,string countryCode)
        {
            
            return await _universalShipmentRepository.GetCTCustomerOverallValue(controlTowerFilter,
                                                                 performanceFilter,currency,countryCode);
        }

        public async Task<object> GetCustomerOrgHistoryValue(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string country,string companyName,string currency)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetCTCustomerOrgHistoryValue(controlTowerFilter,
                                                                 performanceFilter,companyName,country,currency);
        }

        public async Task<object> GetCustomerOrgHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string companyName, string countryCode,string currency)
        {
             DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetCTCustomerOrgHistorySplit(controlTowerFilter,
                                                                 performanceFilter,companyName,countryCode,currency);
        }
    }
}
