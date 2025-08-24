using LogisticalApi.Models.Staff;
using LogisticalApi.Repositories.Interface;
using System;
using System.Security.Claims;

namespace LogisticalApi.Helpers
{
    public class CurrentStaffHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMDbNativeStaffRepository _staffRepository;
        private readonly IMDbNativeOrganizationRepository _organizationRepository;
        private readonly IMDbNativeCompanyRepository _companyRepository;
        public CurrentStaffHelper(IHttpContextAccessor httpContextAccessor, IMDbNativeStaffRepository staffRepository, IMDbNativeOrganizationRepository organizationRepository, IMDbNativeCompanyRepository companyRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _staffRepository = staffRepository;
            _organizationRepository = organizationRepository;
            _companyRepository = companyRepository;
        }
        public CurrentStaff GetCurrentUser()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var identity = httpContext.User.Identity as ClaimsIdentity;

            if (identity != null)
            {
                var userClaims = identity.Claims;
                var orgCode = GetUserCompany(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.PrimarySid)?.Value);

                return new CurrentStaff
                {
                    Id = Guid.Parse(userClaims.FirstOrDefault(o => o.Type == ClaimTypes.PrimarySid)?.Value),
                    FullName = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value,
                    Email = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Email)?.Value,
                    Role = userClaims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value,
                    OrgCode = orgCode,
                    CompanyCode = _companyRepository.GetNativeCompanyByOrganizationCode(orgCode)?.NativeCompanyData?.Code ?? "UNKNOWN"
                };
            }

            return null;
        }

        private string GetUserCompany(string guid)
        {
            var staff = _staffRepository.GetNativeStaffByNativePk(guid);
            return staff.BranchActive ?? string.Empty;
        }
    }
}
