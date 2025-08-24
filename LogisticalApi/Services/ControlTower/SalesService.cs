using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.IControlTower;

namespace LogisticalApi.Services.ControlTower
{
    public class SalesService : ISalesService
    {
        private readonly IMDbUniversalShipmentsRepository _universalShipmentRepository;
        public SalesService(IMDbUniversalShipmentsRepository universalShipmentRepository)
        {
            _universalShipmentRepository = universalShipmentRepository;
        }

        public async Task<List<SalesCTDTO>> GetSales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetSales(controlTowerFilter,
                                                                 performanceFilter,
                                                                 countryCode,
                                                                 currencyCode);
            // return await _universalShipmentRepository.GetSales(controlTowerFilter,
            //                                                      dateType,
            //                                                      countryCode,
            //                                                      performanceFilter.StartDate,
            //                                                      performanceFilter.EndDate,
            //                                                      currencyCode);
        }


        public async Task<List<SalesCTDTO>> GetSalesOrg(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetSalesOrg(controlTowerFilter,
                                                                 dateType,
                                                                 countryCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,
                                                                 currencyCode);
        }

        public async Task<HistoryDevelopmentDto> GetHistoryDevelopmentBySales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesStaffName, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetSalesHistoryDev(controlTowerFilter,
                                                                 performanceFilter,
                                                                 salesStaffName,
                                                                 countryCode, currencyCode);

            // return await _universalShipmentRepository.GetSalesHistoryDev(controlTowerFilter,
            //                                                      dateType,
            //                                                      salesStaffName,
            //                                                      performanceFilter.StartDate,
            //                                                      performanceFilter.EndDate, countryCode,currencyCode);
        }

        public async Task<HistoryDevelopmentDto> GetHistoryDevelopmentBySalesOrg(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesOrgName, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetSalesOrgHistoryDev(controlTowerFilter,
                                                                 dateType,
                                                                 salesOrgName,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate, countryCode, currencyCode);
        }


        public async Task<OverallSalesDto> GetOverallSales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            return await _universalShipmentRepository.GetOverallSales(controlTowerFilter,
                                                                 performanceFilter, 
                                                                 countryCode,
                                                                 currencyCode);
        }

        public async Task<OverallSalesDto> GetOverallSalesOrg(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetOverallSalesOrg(controlTowerFilter,
                                                                 dateType,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,
                                                                 countryCode,
                                                                 currencyCode);
        }

        public async Task<HistorySplitDto> GetHistorySplitBySalesStaff(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesStaffName, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            // return await _universalShipmentRepository.GetHistorySplitBySalesStaff(controlTowerFilter,
            //                                                      dateType,
            //                                                      salesStaffName,
            //                                                      countryCode,
            //                                                      performanceFilter.StartDate,
            //                                                      performanceFilter.EndDate,
            //                                                      currencyCode);
            return await _universalShipmentRepository.GetHistorySplitBySalesStaff(controlTowerFilter,performanceFilter,salesStaffName,countryCode,currencyCode);
        }
        public async Task<HistorySplitDto> GetHistorySplitBySalesOrg(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesOrgName, string countryCode, string currencyCode)
        {
            DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }

            return await _universalShipmentRepository.GetHistorySplitBySalesOrg(controlTowerFilter,
                                                                 dateType,
                                                                 salesOrgName,
                                                                 countryCode,
                                                                 performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,
                                                                 currencyCode);
        }

    }
}
