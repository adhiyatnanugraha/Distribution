using CargowiseLibrary.NativeVessel;

namespace LogisticalApi.Models.CargowiseData
{
    public class CargowiseNativeVessel
    {
        public Guid Id { get; set; }
        public NativeVessel NativeVesselData { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? DeletedBy { get; set; }
    }
}
