using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Services.Interface.INative
{
    public interface INativeCountryService
    {
        CargowiseNativeCountry CreateOrUpdateNativeCountry(CargowiseNativeCountry nativeCountry);
        CargowiseNativeCountryState CreateOrUpdateNativeCountryState(CargowiseNativeCountryState nativeCountry);
        IEnumerable<CargowiseNativeCountry> GetNativeCountries();
        public CargowiseNativeCountry GetNativeCountry(string countryCode);
        public CargowiseNativeCountry GenerateCountryData(string countryCode);
    }
}
