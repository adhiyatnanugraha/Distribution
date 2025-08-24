using CargowiseLibrary.NativeOrganization;
using CargowiseLibrary.NativeStaff;
using CargowiseLibrary.UniversalTransaction;
using LogisticalApi.Models.Staff;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Text.Json.Serialization;

namespace LogisticalApi.Models.CargowiseData
{
    public class CargowiseNativeStaff
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? company { get; set; } = string.Empty;
        public string? Organization { get; set; } = string.Empty;
        public IEnumerable<Organization>? Organizations { get; set; } = new List<Organization>();
        public NativeOrganizationAddressCountry? Country { get; set; }
        public string? City { get; set; } = string.Empty;
        public string? State { get; set; } = string.Empty;
        public string? Address1 {  get; set; } = string.Empty;
        public string? Address2 { get; set; } = string.Empty;
        public int? PostCode { get; set; }
        public string? PhoneNumber { get; set; } = string.Empty;
        public UserRights? UserRights { get; set; } = new UserRights();
        public string? BranchActive { get; set; } // Organization.Code
        public DefaultBranch? DefaultBranch { get; set; } = new DefaultBranch();
        public SalesPerson? SalesPerson { get; set; } = new SalesPerson();
        public UserSettings? UserSettings { get; set; } = new UserSettings();
        public DateTime? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime? SuspendedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? DeletedBy { get; set; }
        public bool IsActive { get; set; }

        [JsonIgnore]
        public string Password { get; set; }
        public ResetPassword? ResetPassword { get; set; }
    }

    public class ResetPassword
    {
        public string Email { get; set; } = string.Empty;
        public string? NewPassword { get; set; }
        [Compare("NewPassword")]
        public string? PasswordConfirmation { get; set; }
        public string? PasswordResetToken { get; set; }
        public DateTime? ResetTokenExpires { get; set; }
        public bool isTokenValid { get; set; } = true;
    }

    public class Organization
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
    }
}
