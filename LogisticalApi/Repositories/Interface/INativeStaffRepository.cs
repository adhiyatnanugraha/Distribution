using LogisticalApi.Dtos.Staff;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Repositories.Interface
{
    public interface INativeStaffRepository
    {
        IEnumerable<CargowiseNativeStaff> GetNativeStaffs();
        IEnumerable<CargowiseNativeStaff> GetNativeStaffWithSearch(string search);
        CargowiseNativeStaff GetNativeStaffByPortalEmail(string portalEmail);
        List<CargowiseNativeStaff> GetNativeStaffByPortalLogin(string portalLogin);
        CargowiseNativeStaff GetNativeStaff(Guid id);
        CargowiseNativeStaff GetNativeStaffByNativePk(string pk);
        CargowiseNativeStaff GetNativeStaffByPortalLoginOrEmail(string portalLogin, string email);
        CargowiseNativeStaff GetStaffByUsernameAndPassword(string username, string password);
        CargowiseNativeStaff GetStaffByEmail(string username);
        CargowiseNativeStaff CreateNewUserDemo(CargowiseNativeStaff newUser);
        CargowiseNativeStaff CreateNativeStaff(CargowiseNativeStaff nativeStaff);
        CargowiseNativeStaff UpdateNativeStaff(CargowiseNativeStaff nativeStaff);
        CargowiseNativeStaff CreateNativeStaffWithNative(CargowiseNativeStaff nativeStaff);
        CargowiseNativeStaff CreateOrUpdateNativeStaff(CargowiseNativeStaff nativeStaff);
        CargowiseNativeStaff GetNativeStaffByCustomerId(string customerId);


        string GeneratePassword();
        bool DeleteStaff(Guid id);
    }
}
