using CargowiseLibrary.NativeCompany;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Dtos
{
    public class CargowiseNativeCompanyDto
    {
        public Guid Id { get; set; }
        public NativeCompany NativeCompanyData { get; set; }
        public CargowiseNativeCompanyDto() { }
        public CargowiseNativeCompanyDto(CargowiseNativeCompany cargowiseNativeCompany)
        {
            Id = cargowiseNativeCompany.Id;
            NativeCompanyData = cargowiseNativeCompany.NativeCompanyData;
        }
    }
}
