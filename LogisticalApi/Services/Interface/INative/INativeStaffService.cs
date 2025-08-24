using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Staff;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;

namespace LogisticalApi.Services.Interface.INative
{
    public interface INativeStaffService
    {
        IEnumerable<CargowiseNativeStaff> GetNativeStaffs(string? search, string? status);
        IEnumerable<dynamic> GetNativeStaffStats(string search);
        CargowiseNativeStaff GetNativeStaff(Guid id);
        CargowiseNativeStaffDto GetNativeStaffJoinModuleTemplate(Guid id);
        CargowiseNativeStaffDto GetNativeStaffWithModuleTemplate(Guid id);
        CargowiseNativeStaff GetNativeStaffByPortalEmail(string portalEmail);
        CargowiseNativeStaff CreateOrUpdateNativeStaff(CargowiseNativeStaff nativeStaff);
        CargowiseNativeStaff CreateNativeStaff(CreateStaffRequestDto postCreate, CurrentStaff currentStaff);
        CargowiseNativeStaff UpdateNativeStaff(UpdateDataStaffRequestDto updateStaff, CurrentStaff currentStaff);
        CargowiseNativeStaff UpdateForgotPasswordStaffData(string email);
        CargowiseNativeStaff ResetPasswordRequest(ResetPasswordDto resetPasswordData);
        bool UpdateStatusStaff(UpdateStatusStaff updateStatusBody);
        List<ModuleTemplates> GetModuleTemplates(ModuleTemplateFilterDto filterModule);
        Task<object> GetAdminBranchAsync(Guid id);
        bool SwitchBranch(Guid staffId, string branchCode);
        List<string> GetBranchList(Guid id);
    }
}
