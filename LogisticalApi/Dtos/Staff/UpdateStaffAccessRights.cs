using LogisticalApi.Models;

namespace LogisticalApi.Dtos.Staff
{
    public class UpdateStaffAccessRights
    {
        public Guid Id { get; set; }
        public List<ModuleAccess> ModuleAccessList { get; set; }
    }
}
