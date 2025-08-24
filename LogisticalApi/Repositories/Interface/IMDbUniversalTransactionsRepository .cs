using CargowiseLibrary.UniversalTransaction;
using LogisticalApi.Dtos;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbUniversalTransactionsRepository
    {
        CargowiseUniversalTransaction GetUniversalTransaction(Guid id);
        CargowiseUniversalTransaction GetUniversalTransactionByInvoiceKey(string invoiceKey);
        CargowiseUniversalTransaction CreateUniversalTransaction(CargowiseUniversalTransaction transaction);
        Task<bool> CreateManyUniversalTransactionAsync(List<CargowiseUniversalTransaction> transactions);
        Task<bool> CreateManyUniversalTransactionAsync(List<CargowiseUniversalTransaction> transactions, bool useTransaction);
        CargowiseUniversalTransaction UpdateUniversalTransaction(CargowiseUniversalTransaction transaction);
        CargowiseUniversalTransaction UpdateUniversalTransactionByInvoiceKey(CargowiseUniversalTransaction transaction);
        Task<object> GetCTFinProfitAndLoss(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode,string currencyCode);
        Task<object> GetCTFinCreditLimit(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode,string currencyCode);
        Task<object> GetCTFinAvgMonthly(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode,string currencyCode);
        Task<object> GetCTFinHistoryDevelopment(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode,string currencyCode,string keySearch);
        Task<object> GetCTFinHistorySplit(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode,string currencyCode,string keySearch);

    }
}
