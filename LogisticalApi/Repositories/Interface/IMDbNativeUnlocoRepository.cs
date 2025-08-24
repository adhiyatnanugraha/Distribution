using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbNativeUnlocoRepository
    {
        CargowiseNativeUnloco CreateOrUpdateNativeUnloco(CargowiseNativeUnloco nativeUnloco);
        CargowiseNativeUnloco CreateNativeUnloco(CargowiseNativeUnloco nativeUnloco);
        CargowiseNativeUnloco GetNativeUnloco(string pk);
        IEnumerable<CargowiseNativeUnloco> GetNativeUnlocos();
        IEnumerable<CargowiseNativeUnloco> GetNativeUnlocosSearch(string search);
    }
}
