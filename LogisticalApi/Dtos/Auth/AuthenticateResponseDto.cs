using LogisticalApi.Dtos.Staff;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;

namespace LogisticalApi.Dtos.Auth
{
    public class AuthenticateResponseDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public UserRightsDto UserRights { get; set; } = new UserRightsDto();
        //public string OrganizationCode { get; set; }
        private readonly CargowiseNativeStaff _user;

        public AuthenticateResponseDto(CargowiseNativeStaff user, string token)
        {
            Id = user.Id;
            Email = user.Email;
            //OrganizationCode = user.Organizations.FirstOrDefault()?.Code ?? string.Empty;
            Token = token;
            if (user.UserRights != null)
            {
                
                UserRights = new UserRightsDto
                {
                    Roles = new RoleDto
                    {
                        RoleType = user.UserRights.Role.RoleType.ToString(),
                        Department = user.UserRights.Role.Department,
                        Description = user.UserRights.Role.RoleDescription
                    },
                    Branches = user.UserRights.Branches.Where(b => b.Code == user.BranchActive).Select(b => new BranchesDto
                    {
                        Code = b.Code,
                        ModuleAccessList = b.ModuleAccessList?.Select(m => new ModuleAccessDto
                        {
                            ModuleTemplateId = m.ModuleTemplateId,
                            Access = m.Access
                        }).ToList() ?? new List<ModuleAccessDto>()
                    }).ToList()
                };
            }

            _user = user;
        }

        public CargowiseNativeStaff GetUser()
        {
            return _user;
        }

    }
}
