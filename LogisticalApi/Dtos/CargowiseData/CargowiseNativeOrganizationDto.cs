using CargowiseLibrary.NativeOrganization;

namespace LogisticalApi.Dtos
{
    public class CargowiseNativeOrganizationDto
    {
        public Guid Id { get; set; }
        public NativeOrganization NativeOrganizationData { get; set; }
    }
}
