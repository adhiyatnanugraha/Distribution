using CargowiseLibrary.NativeOrganization;
using CargowiseLibrary.NativeStaff;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Dtos.Staff
{
    public class FilterStaffDto
    {
        public string? FullName { get; set; }
        public string? Status { get; set; }
    }

    public class CargowiseNativeStaffDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Organizations { get; set; } = string.Empty;
        public IEnumerable<Organization> Organization { get; set; }
        public NativeOrganizationAddressCountry Country { get; set; }
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public int PostCode { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string BranchActive { get; set; }
        public UserRightsDto UserRights { get; set; } = new UserRightsDto();
        public DefaultBranchDto DefaultBranch { get; set; } = new DefaultBranchDto();
        public SalesPersonDto SalesPerson { get; set; } = new SalesPersonDto();
        public UserSettingDto UserSetting { get; set; } = new UserSettingDto();
        public DateTime? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime? SuspendedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? DeletedBy { get; set; }
        public bool IsActive { get; set; }

    }
    public class RoleDto
    {
        public string RoleType { get; set; }
        public string Department { get; set; }
        public string Description { get; set; }

    }
    public class DefaultBranchDto
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
    public class SalesPersonDto
    {
        public BranchsDto Branch { get; set; } = new BranchsDto();
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class BranchsDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
    public class UserRightsDto
    {
        public RoleDto Roles { get; set; } = new RoleDto();
        public List<BranchesDto> Branches { get; set; } = new List<BranchesDto>();
    }

    public class BranchesDto
    {
        public string Code { get; set; }
        public List<ModuleAccessDto> ModuleAccessList { get; set; } = new List<ModuleAccessDto>();
    }

    public class ModuleAccessDto
    {
        public Guid ModuleTemplateId { get; set; }
        public Access Access { get; set; }
    }

    public class UserSettingDto
    {
        public VisualPreferencesDto VisualPreferences { get; set; } = new VisualPreferencesDto();
        public PortalPreferencesDto PortalPreferences { get; set; } = new PortalPreferencesDto();
    }
    public class VisualPreferencesDto
    {
        public string PortalModes { get; set; }
        public string Medium { get; set; }
        public string ColorPallete { get; set; }
    }
    public class PortalPreferencesDto
    {
        public string Language { get; set; } = "en";
        public string TimeZone { get; set; }
        public string UTC { get; set; }
        public string Notification { get; set; }
        public string CurrencyDecimalPoint { get; set; }
        public DefaultWeightMeasureDto DefaultWeightMeasure { get; set; } = new DefaultWeightMeasureDto();
        public string WeightDecimalPoint { get; set; }
        public DefaultVolumeMeasureDto DefaultVolumeMeasure { get; set; } = new DefaultVolumeMeasureDto();
        public string VolumeDecimalPoint { get; set; }
    }

    public class SwitchBranchDto
    {
        public string BranchCode { get; set; } = string.Empty;
    }
    public class DefaultWeightMeasureDto
    {
        public string Code { get; set; } = "KG";
        public string Description { get; set; } = "Kilogram";
    }
    public class DefaultVolumeMeasureDto
    {
        public string Code { get; set; } = "M3";
        public string Description { get; set; } = "Cubic Meter";
    }
}
