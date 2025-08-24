using CargowiseLibrary.NativeUnloco;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Services.Interface.INative
{
    public interface INativeUnlocoService
    {
        CargowiseNativeUnloco CreateOrUpdateNativeUnloco(CargowiseNativeUnloco cargowiseNativeOrganization);
        UNLOCOData GetNativeUnlocoByCode(string code);
        IEnumerable<CargowiseNativeUnloco> GetNativeUnlocos();
        IEnumerable<CargowiseNativeUnloco> GetNativeUnlocosSearch(string search);

    }
}
