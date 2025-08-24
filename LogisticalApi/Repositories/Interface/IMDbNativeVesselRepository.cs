using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbNativeVesselRepository
    {
        CargowiseNativeVessel CreateOrUpdateNativeVessel(CargowiseNativeVessel nativeVessel);
        CargowiseNativeVessel CreateNativeVessel(CargowiseNativeVessel nativeVessel);
        CargowiseNativeVessel GetNativeVessel(string pk);
        IEnumerable<CargowiseNativeVessel> GetNativeVessels();
        IEnumerable<CargowiseNativeVessel> GetNativeVesselsSearch(string search);
    }
}
