using CargowiseLibrary.NativeOrganization;
using LogisticalApi.Models.CargowiseData;
using System.ComponentModel.DataAnnotations;
namespace LogisticalApi.Dtos.Staff
{
    public class CreateStaffRequestDto
    {
        public string? FullName { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public string? Company { get; set; } = string.Empty;
        public string? Organizations { get; set; } = string.Empty;
        public IEnumerable<Organization>? Organization { get; set; }
        public NativeOrganizationAddressCountry? Country { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Address1 { get; set; } = string.Empty;
        public string? Address2 { get; set; } = string.Empty;
        public int? PostCode { get; set; }
        public string? PhoneNumber { get; set; } = string.Empty;
        public DefaultBranchDto? DefaultBranch { get; set; } = new DefaultBranchDto();
        public SalesPersonDto? SalesPerson { get; set; } = new SalesPersonDto();
        public UserRightsDto? UserRights { get; set; } = new UserRightsDto();
        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class CurrencyTransaction
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }

}
