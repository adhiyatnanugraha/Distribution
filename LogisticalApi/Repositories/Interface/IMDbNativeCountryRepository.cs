using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbNativeCountryRepository
    {
        CargowiseNativeCountry CreateOrUpdateNativeCountry(CargowiseNativeCountry nativeCountry);
        CargowiseNativeCountry CreateNativeCountry(CargowiseNativeCountry nativeCountry);
        CargowiseNativeCountry GetNativeCountry(string pk);
        CargowiseNativeCountry GetNativeCountryByCode(string code);
        IEnumerable<CargowiseNativeCountry> GetNativeCountries();
    }
}
