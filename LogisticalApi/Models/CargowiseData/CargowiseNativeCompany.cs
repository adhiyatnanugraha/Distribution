using CargowiseLibrary.NativeCompany;

namespace LogisticalApi.Models.CargowiseData
{
    public class CargowiseNativeCompany
    {
        public Guid Id { get; set; }
        public NativeCompany NativeCompanyData { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime DeletedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? DeletedBy { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }
}
