using CargowiseLibrary.NativeVessel;

namespace LogisticalApi.Dtos
{
    public class CargowiseNativeVesselDto
    {
        public Guid Id { get; init; }
        public NativeVessel NativeVesselData { get; set; }
    }
}
