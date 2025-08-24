using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbNativeCountryStateRepository
    {
        CargowiseNativeCountryState CreateOrUpdateNativeCountryState(CargowiseNativeCountryState nativeCountry);
        CargowiseNativeCountryState CreateNativeCountryState(CargowiseNativeCountryState nativeCountry);
        CargowiseNativeCountryState GetNativeCountryState(string pk);
        IEnumerable<CargowiseNativeCountryState> GetNativeCountrieStates();
        IList<CargowiseNativeCountryState> GetAllNativeCountryStateByCountryId(Guid nativeCountryId);
    }
}
