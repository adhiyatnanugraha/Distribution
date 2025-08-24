using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Services.Interface
{
    public interface IUniversalTransactionService
    {
        CargowiseUniversalTransaction GetUniversalTransaction(Guid id);
        CargowiseUniversalTransaction CreateUniversalTransaction(CargowiseUniversalTransaction transaction);
        CargowiseUniversalTransaction UpdateUniversalTransaction(CargowiseUniversalTransaction transaction);
        object RequestTransactionFromCW();
        object InsertTransactionFromCW(List<IFormFile> xmlFiles);
        object GetUniversalTransactionXMLData();
    }
}
