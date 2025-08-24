using CargowiseLibrary.NativeOrganization;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Dtos.Staff
{
    public class UpdateDataStaffRequestDto
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; } = string.Empty;
        public IEnumerable<Organization> Organization { get; set; }
        public NativeOrganizationAddressCountry? Country { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? AddressDetails { get; set; }
        public string? Address2 { get; set; }
        public int? PostCode { get; set; }
        public string? HomePhoneNumber { get; set; } = string.Empty;
        public string? ContactName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public List<ModuleAccess> ModuleAccessList { get; set; }
    }
}
