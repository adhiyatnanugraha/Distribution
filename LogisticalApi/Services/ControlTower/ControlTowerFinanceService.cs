using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.IControlTower;

namespace LogisticalApi.Services.ControlTower
{
    public class ControlTowerFinanceService : IControlTowerFinanceService
    {
        private readonly IMDbUniversalShipmentsRepository _universalShipmentRepository;
        private readonly IMDbUniversalTransactionsRepository _universalTransactionsRepository;
        public ControlTowerFinanceService(IMDbUniversalShipmentsRepository universalShipmentRepository,IMDbUniversalTransactionsRepository universalTransactionRepository)
        {
            _universalShipmentRepository = universalShipmentRepository;
            _universalTransactionsRepository = universalTransactionRepository;
        }

        public async Task<object> GetOutstandingInvoices(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string dateSource,string countryCode,string currency)
        {
             DateType dateType = DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = DateType.Departure;
            }
            return await _universalShipmentRepository.GetCTFinanceOutstandingInvoices(controlTowerFilter,dateType,performanceFilter.StartDate,
                                                                 performanceFilter.EndDate,dateSource,countryCode,currency);
        }

        public async Task<object> GetProfitAndLoss(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currency)
        {
            CargowiseLibrary.UniversalTransaction.DateType dateType = CargowiseLibrary.UniversalTransaction.DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy) && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = CargowiseLibrary.UniversalTransaction.DateType.Departure;
            }
            return await _universalTransactionsRepository.GetCTFinProfitAndLoss(controlTowerFilter,dateType
            ,performanceFilter.StartDate,performanceFilter.EndDate,countryCode,currency);
        }

        public async Task<object> GetCreditLimit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currency)
        {
            CargowiseLibrary.UniversalTransaction.DateType dateType = CargowiseLibrary.UniversalTransaction.DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = CargowiseLibrary.UniversalTransaction.DateType.Departure;
            }
            return await _universalTransactionsRepository.GetCTFinCreditLimit(controlTowerFilter,dateType
            ,performanceFilter.StartDate,performanceFilter.EndDate,countryCode,currency);
        }

        public async Task<object> GetAvgMonthly(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currency)
        {
            CargowiseLibrary.UniversalTransaction.DateType dateType = CargowiseLibrary.UniversalTransaction.DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = CargowiseLibrary.UniversalTransaction.DateType.Departure;
            }
            return await _universalTransactionsRepository.GetCTFinAvgMonthly(controlTowerFilter,dateType
            ,performanceFilter.StartDate,performanceFilter.EndDate,countryCode,currency);
        }

        public async Task<object> GetHistoryDevelopment(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currency, string searchKey)
        {
            CargowiseLibrary.UniversalTransaction.DateType dateType = CargowiseLibrary.UniversalTransaction.DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = CargowiseLibrary.UniversalTransaction.DateType.Departure;
            }
            return await _universalTransactionsRepository.GetCTFinHistoryDevelopment(controlTowerFilter,dateType
            ,performanceFilter.StartDate,performanceFilter.EndDate,countryCode,currency,searchKey);
        }
        public async Task<object> GetHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currency, string searchKey)
        {
            CargowiseLibrary.UniversalTransaction.DateType dateType = CargowiseLibrary.UniversalTransaction.DateType.Arrival;

            if (!string.IsNullOrEmpty(performanceFilter.ShipmentDateBy)
            && performanceFilter.ShipmentDateBy.ToLower().Equals("etd"))
            {
                dateType = CargowiseLibrary.UniversalTransaction.DateType.Departure;
            }
            return await _universalTransactionsRepository.GetCTFinHistorySplit(controlTowerFilter,dateType
            ,performanceFilter.StartDate,performanceFilter.EndDate,countryCode,currency,searchKey);
        }
    }
}
