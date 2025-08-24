using CargowiseLibrary.NativeOrganization;
using CargowiseLibrary.NativeStaff;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Staff;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.IGlobalFunction;
using LogisticalApi.Services.Interface.INative;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Net.Http;
using System.Threading.Tasks;
using Country = CargowiseLibrary.NativeOrganization.NativeOrganizationAddressCountry;
using System.Net;
using Newtonsoft.Json.Linq;
using CargowiseLibrary.NativeCountry;
using AndreMarcondesTeixeira;

namespace LogisticalApi.Services.Native
{
    public class NativeStaffService : INativeStaffService
    {
        private readonly IMDbNativeStaffRepository _repository;
        private readonly IMDbNativeOrganizationRepository _orgRepository;
        private readonly IMetadataService _metadataService;
        private readonly INativeCountryService _nativeCountryService;
        public NativeStaffService(IMDbNativeStaffRepository repository, IMDbNativeOrganizationRepository organizationRepository, IMetadataService metadataService, INativeCountryService nativeCountry)
        {
            this._repository = repository;
            _orgRepository = organizationRepository;
            _metadataService = metadataService;
            _nativeCountryService = nativeCountry;
        }

        public IEnumerable<CargowiseNativeStaff> GetNativeStaffs(string? search, string? status)
        {
            return _repository.GetNativeStaffs(search, status);
        }
        public IEnumerable<dynamic> GetNativeStaffStats(string search)
        {
            return _repository.GetNativeStaffStats(search);
        }
        public CargowiseNativeStaff GetNativeStaffByPortalEmail(string portalEmail)
        {
            return _repository.GetNativeStaffByPortalEmail(portalEmail);
        }
        public CargowiseNativeStaff GetNativeStaff(Guid id)
        {
            return _repository.GetNativeStaff(id);
        }
        public async Task<object> GetAdminBranchAsync(Guid id)
        {
            var staff = GetNativeStaff(id);
            var org = _orgRepository.GetNativeOrganizationByOrgCode(staff.BranchActive);

            var orgCode = org.NativeOrganizationData.Code ?? string.Empty;
            var orgName = org.NativeOrganizationData.FullName ?? string.Empty;

            object branch = new
            {
                Code = orgCode,
                Name = orgName
            };

            string city = org.NativeOrganizationData.OrgAddressCollection?
                              .FirstOrDefault(o => o.City != null)?.City ?? string.Empty;
            string state = org.NativeOrganizationData.OrgAddressCollection?
                               .FirstOrDefault(o => o.State != null)?.State ?? string.Empty;
            string postCode = org.NativeOrganizationData.OrgAddressCollection?
                                  .FirstOrDefault(o => o.PostCode != null)?.PostCode ?? string.Empty;
            var countryCode = org.NativeOrganizationData.OrgAddressCollection?
                                  .FirstOrDefault(o => o.CountryCode.Code != null)?.CountryCode.Code;

            if (string.IsNullOrEmpty(countryCode))
            {
                throw new Exception("Country code not found.");
            }

            Country country = new Country()
            {
                Code = countryCode,
                Name = _metadataService.GetCountryById(countryCode)
            };
            CargowiseNativeCountry nativeCountry = new CargowiseNativeCountry();
            nativeCountry = _nativeCountryService.GetNativeCountry(countryCode);
            if(nativeCountry == null)
            {
                nativeCountry = _nativeCountryService.GenerateCountryData(countryCode);
            }
            CargowiseLibrary.UniversalShipment.Currency currencyResult = new CargowiseLibrary.UniversalShipment.Currency()
            {
                Code = nativeCountry.NativeCountryData.LocalCurrency.Code,
                Description = AndreMarcondesTeixeira.Currency.GetByLetterCode(nativeCountry.NativeCountryData.LocalCurrency.Code).Name
            };
            
            

            return new
            {
                Branch = branch,
                City = city,
                State = state,
                PostCode = postCode,
                Country = country,
                Currency = currencyResult
            };
        }

        public CargowiseNativeStaffDto GetNativeStaffJoinModuleTemplate(Guid id)
        {
            return _repository.GetNativeStaffJoinModuleTemplate(id);
        }
        public CargowiseNativeStaff CreateOrUpdateNativeStaff(CargowiseNativeStaff nativeStaff)
        {
            return _repository.CreateOrUpdateNativeStaff(nativeStaff);
        }
        
        public CargowiseNativeStaff CreateNativeStaff(CreateStaffRequestDto postCreate, CurrentStaff currentStaff)
        {
            var id = Guid.NewGuid();

            // Check is role allowed to have a branch more than one
            // Begin
            // Convert postCreate.UserRights.Roles.RoleType to enum RoleType
            RoleType roleType = (RoleType)Enum.Parse(typeof(RoleType), postCreate.UserRights.Roles.RoleType, ignoreCase: true);

            if (postCreate != null && roleType == RoleType.Regular && roleType == RoleType.Management)
                throw new Exception($"{roleType} does not have access to have more than one branch");

            var organizationCollection = postCreate.Organization
            .Select(organization => new Organization
            {
                Name = organization.Name,
                Code = organization.Code
            });
            // End

            // Check accessible module
            // Begin
            var accessibleModule = _repository.GetAccessibleModuleByRole(roleType);
            var allowedModuleIds = accessibleModule.Select(m => m.Id).ToHashSet();
            foreach (var branch in postCreate.UserRights.Branches)
            {
                var invalidModules = branch.ModuleAccessList
                    .FirstOrDefault(m => !allowedModuleIds.Contains(m.ModuleTemplateId));
                if (invalidModules != null)
                {
                    var moduleName = accessibleModule
                        .FirstOrDefault(m => m.Id == invalidModules.ModuleTemplateId)?.ModuleName ?? invalidModules.ModuleTemplateId.ToString();

                    throw new Exception($"Module {moduleName} is not allowed for role {postCreate.UserRights.Roles.RoleType}");
                }
            }
            // End

            var branchList = postCreate.UserRights.Branches
                 .Select(branch =>
                 {
                     var modules = branch.ModuleAccessList
                     .Select(module =>
                     {
                         var moduleTemplate = accessibleModule
                         .FirstOrDefault(m => m.Id == module.ModuleTemplateId);

                         return new ModuleAccess
                         {
                             ModuleTemplateId = module.ModuleTemplateId,
                             ModuleTemplateName = moduleTemplate?.ModuleName ?? "Unknown Module",
                             Access = module.Access
                         };
                     }).ToList();

                     return new Branches
                     {
                         Code = branch.Code,
                         ModuleAccessList = modules
                     };
                 }).ToList();

            UserRights userRights = new UserRights()
            {
                Role = new Role()
                {
                    RoleType = roleType,
                    Department = postCreate.UserRights.Roles.Department,
                    RoleDescription = postCreate.UserRights.Roles.Description
                },
                Branches = branchList
            };

            /*UserSettings userSettings = new UserSettings()
            {
                VisualPreferences = new VisualPreferences()
                {
                    PortalModes = postCreate.UserSetting.VisualPreferences.PortalModes,
                    Medium = postCreate.UserSetting.VisualPreferences.Medium,
                    ColorPallete = postCreate.UserSetting.VisualPreferences.ColorPallete
                },
                PortalPreferences = new PortalPreferences()
                {
                    Language = postCreate.UserSetting.PortalPreferences.Language,
                    TimeZone = postCreate.UserSetting.PortalPreferences.TimeZone,
                    UTC = postCreate.UserSetting.PortalPreferences.UTC,
                    Notification = postCreate.UserSetting.PortalPreferences.Notification,
                    CurrencyDecimalPoint = postCreate.UserSetting.PortalPreferences.CurrencyDecimalPoint,
                    DefaultWeightMeasure = new DefaultWeightMeasure
                    {
                        Code = postCreate.UserSetting.PortalPreferences.DefaultWeightMeasure.Code,
                        Description = postCreate.UserSetting.PortalPreferences.DefaultWeightMeasure.Description
                    },
                    WeightDecimalPoint = postCreate.UserSetting.PortalPreferences.WeightDecimalPoint,
                    DefaultVolumeMeasure =  new DefaultVolumeMeasure
                    {
                        Code = postCreate.UserSetting.PortalPreferences.DefaultVolumeMeasure.Code,
                        Description = postCreate.UserSetting.PortalPreferences.DefaultVolumeMeasure.Description
                    },
                    VolumeDecimalPoint = postCreate.UserSetting.PortalPreferences.VolumeDecimalPoint
                }
            };*/

            var newUser = new CargowiseNativeStaff
            {
                Id = id,
                Email = postCreate.Email,
                FullName = postCreate.FullName,
                company = postCreate.Company,
                Organization = postCreate.Organizations,
                Organizations = organizationCollection,
                Country = postCreate.Country,
                City = postCreate.City,
                State = postCreate.State,
                Address1 = postCreate.Address1,
                Address2 = postCreate.Address2,
                PostCode = (int)postCreate.PostCode,
                PhoneNumber = postCreate.PhoneNumber,
                UserRights = userRights,
                BranchActive = organizationCollection?.FirstOrDefault()?.Code
                    ?? throw new InvalidOperationException("At least one organization is required to set BranchActive."),
                DefaultBranch = new DefaultBranch
                {
                    Name = postCreate.DefaultBranch?.Name,
                    Code = postCreate.DefaultBranch?.Code,
                    Email = postCreate.DefaultBranch?.Email
                },
                SalesPerson = new SalesPerson
                {
                    
                    Name = postCreate.SalesPerson?.Name,
                    Email = postCreate.SalesPerson?.Email
                },
                IsActive = true,
                Password = BCrypt.Net.BCrypt.HashPassword(postCreate.Password),
                CreatedAt = DateTime.Now,
                ResetPassword = null,
                CreatedBy = currentStaff.Id,
                UpdatedBy = currentStaff.Id,
                UpdatedAt = DateTime.Now,
            };

            return _repository.CreateNativeStaff(newUser);
        }

        public CargowiseNativeStaff UpdateNativeStaff(UpdateDataStaffRequestDto updateStaff, CurrentStaff currentStaff)
        {
            var getStaff = _repository.GetNativeStaff(updateStaff.Id);
            if (getStaff is null) return null;

            var organizationCollection = updateStaff.Organization
            .Select(organization => new Organization
            {
                Name = organization.Name,
                Code = organization.Code
            });
            getStaff.FullName = updateStaff.FullName;
            getStaff.Organizations = organizationCollection;
            getStaff.Country = updateStaff.Country;
            getStaff.City = updateStaff.City;
            getStaff.State = updateStaff.State;
            getStaff.PostCode = (int)updateStaff.PostCode;
            getStaff.PhoneNumber = updateStaff.PhoneNumber;
            getStaff.UpdatedAt = DateTime.Now;
            getStaff.UpdatedBy = currentStaff.Id;
            if (updateStaff.ModuleAccessList != null && updateStaff.ModuleAccessList.Count > 0)
            {
                foreach (var branch in getStaff.UserRights.Branches)
                {
                    branch.ModuleAccessList = updateStaff.ModuleAccessList;
                }
            }

            return _repository.UpdateNativeStaff(getStaff);
        }
        public CargowiseNativeStaff UpdateForgotPasswordStaffData(string email)
        {
            var user = _repository.GetNativeStaffByPortalEmail(email);
            ResetPassword resetPassword = new ResetPassword();
            resetPassword.Email = email;
            resetPassword.PasswordResetToken = CreateRandomToken();
            resetPassword.ResetTokenExpires = DateTime.UtcNow.AddDays(1);
            user.ResetPassword = resetPassword;
            var updatedStaff = _repository.UpdateForgotPasswordStaffData(user);
            return updatedStaff;
        }
        public CargowiseNativeStaff ResetPasswordRequest(ResetPasswordDto staffData)
        {
            
            var user = _repository.GetTokenResetPassword(staffData.PasswordResetToken);
            if (DateTime.UtcNow >= user?.ResetPassword?.ResetTokenExpires)
            {
                throw new InvalidOperationException("The password reset token has expired. Please initiate the forgot password process again.");
            }
            user.Password = BCrypt.Net.BCrypt.HashPassword(staffData.NewPassword); ;
            user.UpdatedAt = DateTime.UtcNow;
            user.ResetPassword.PasswordResetToken = null;
            user.ResetPassword.ResetTokenExpires = null;
            var updatedStaff = _repository.UpdateNativeStaff(user);
            return updatedStaff;
        }

        public bool UpdateStatusStaff(UpdateStatusStaff updateStatusStaff)
        {
            return _repository.UpdateStatusStaff(updateStatusStaff);
        }


        private string CreateRandomToken()
        {
            return Convert.ToHexString(RandomNumberGenerator.GetBytes(64));
        }

        public List<ModuleTemplates> GetModuleTemplates(ModuleTemplateFilterDto filterModule)
        {
            return _repository.GetModuleTemplates(filterModule);
        }

        public CargowiseNativeStaffDto GetNativeStaffWithModuleTemplate(Guid id)
        {
            return _repository.GetNativeStaffWithModuleTemplate(id);
        }

        public bool SwitchBranch(Guid staffId, string branchCode)
        {
            var staff = _repository.GetNativeStaff(staffId);
            if (staff == null) return false;

            staff.BranchActive = branchCode;
            staff.UpdatedAt = DateTime.UtcNow;
            _repository.UpdateNativeStaff(staff);
            return true;
        }

        public List<string> GetBranchList(Guid staffId)
        {
            var staff = _repository.GetNativeStaff(staffId);
            if (staff == null || staff.Organizations == null)
            {
                throw new Exception("No organizations found for this staff.");
            }
            return staff.Organizations.Select(o => o.Code).ToList();
        }
    }
}
