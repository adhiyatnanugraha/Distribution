using CargowiseLibrary.NativeVessel;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Services.Interface
{
    public interface INativeVesselService
    {
        VesselData GetNativeVesselByCode(string code);
        IEnumerable<CargowiseNativeVessel> GetNativeVessels();
        IEnumerable<CargowiseNativeVessel> GetNativeVesselsSearch(string search);
        CargowiseNativeVessel CreateOrUpdateNativeVessel(CargowiseNativeVessel nativeVessel);
    }
}
