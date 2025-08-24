using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Staff;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbNativeStaffRepository
    {
        IEnumerable<CargowiseNativeStaff> GetNativeStaffs(string? search, string? status);
        IEnumerable<dynamic> GetNativeStaffStats(string search);
        CargowiseNativeStaff GetNativeStaffByPortalEmail(string portalEmail);
        bool UpdateLastLogin(Guid id, DateTime lastLogin);
        CargowiseNativeStaff GetTokenResetPassword(string token);
        CargowiseNativeStaff GetNativeStaff(Guid id);
        CargowiseNativeStaffDto GetNativeStaffJoinModuleTemplate(Guid id);
        CargowiseNativeStaffDto GetNativeStaffWithModuleTemplate(Guid id);
        CargowiseNativeStaff GetNativeStaffByNativePk(string pk);
        CargowiseNativeStaff GetStaffByEmail(string email);
        CargowiseNativeStaff CreateNativeStaff(CargowiseNativeStaff nativeStaff);
        CargowiseNativeStaff UpdateNativeStaff(CargowiseNativeStaff nativeStaff);
        CargowiseNativeStaff UpdateForgotPasswordStaffData(CargowiseNativeStaff nativeStaff);
        CargowiseNativeStaff CreateOrUpdateNativeStaff(CargowiseNativeStaff nativeStaff);
        CargowiseNativeStaff ChangeUserRights(CargowiseNativeStaff nativeStaff);
        List<ModuleTemplates> GetModuleTemplates(ModuleTemplateFilterDto filterModule);
        List<ModuleTemplates> GetAccessibleModuleByRole(RoleType role);
        ModuleTemplates GetModuleTemplateByName(string moduleName);
        bool UpdateStatusStaff(UpdateStatusStaff updateStatusStaff);

        string GeneratePassword();

    }
}
