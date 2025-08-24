using CargowiseLibrary.NativeUnloco;

namespace LogisticalApi.Models.CargowiseData
{
    public class CargowiseNativeUnloco
    {
        public Guid Id { get; set; }
        public NativeUNLOCO NativeUnlocoData { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime DeletedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? DeletedBy { get; set; }
        public bool IsDeleted { get; set; }
    }
}
