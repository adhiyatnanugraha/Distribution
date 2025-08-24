using CargowiseLibrary.NativeOrganization;
using LogisticalApi.Models;

namespace LogisticalApi.Dtos.CargowiseData
{
    public class CargowiseNativeStaffCurrentStaffDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public List<ModuleAccess> ModuleAccessList { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string JobTittle {  get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime? SuspendedAt { get; set; }
        public string Role { get; set; }
        public string OrganizationCode { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public NativeOrganizationAddressCountry Country { get; set; }
        public string BankName { get; set; }
        public string WorkPhone { get; set; }
        public string MobilePhone { get; set; }
        public string HomePhone { get; set; }
        public Boolean IsActive {  get; set; }
    }
}
