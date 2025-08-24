using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Staff;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Staff;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text;
using System.Text.RegularExpressions;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbNativeStaffRepository : IMDbNativeStaffRepository
    {
        private const string _collectionName = "NativeStaffs1";
        private const string _collectionModuleTemplate = "ModuleTemplates1";
        private readonly IMongoCollection<CargowiseNativeStaff> _cargowiseNativeStaffCollection;
        private readonly IMongoCollection<ModuleTemplates> _moduleTemplateCollection;
        private readonly FilterDefinitionBuilder<CargowiseNativeStaff> _filterBuilder = Builders<CargowiseNativeStaff>.Filter;
        private readonly FilterDefinitionBuilder<ModuleTemplates> _filterModuleBuilder = Builders<ModuleTemplates>.Filter;
        public MDbNativeStaffRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _cargowiseNativeStaffCollection = database.GetCollection<CargowiseNativeStaff>(_collectionName);
            _moduleTemplateCollection = database.GetCollection<ModuleTemplates>(_collectionModuleTemplate);
        }
        public CargowiseNativeStaff CreateOrUpdateNativeStaff(CargowiseNativeStaff nativeStaff)
        {
            var filter = _filterBuilder.Eq(item => item.Id, nativeStaff.Id);
            var result = _cargowiseNativeStaffCollection.Find(filter).SingleOrDefault();
            return result == UpdateNativeStaff(nativeStaff) ? CreateNativeStaff(nativeStaff) : result;
        }
        public string GeneratePassword()
        {
            int length = 8;
            bool nonAlphanumeric = false;
            bool digit = false;
            bool lowercase = false;
            bool uppercase = false;

            StringBuilder password = new();
            Random random = new();

            while (password.Length < length)
            {
                char c = (char)random.Next(32, 126);

                password.Append(c);

                if (char.IsDigit(c))
                    digit = false;
                else if (char.IsLower(c))
                    lowercase = false;
                else if (char.IsUpper(c))
                    uppercase = false;
                else if (!char.IsLetterOrDigit(c))
                    nonAlphanumeric = false;
            }

            if (nonAlphanumeric)
                password.Append((char)random.Next(33, 48));
            if (digit)
                password.Append((char)random.Next(48, 58));
            if (lowercase)
                password.Append((char)random.Next(97, 123));
            if (uppercase)
                password.Append((char)random.Next(65, 91));

            return password.ToString();
        }
        public CargowiseNativeStaff? GetNativeStaffByNativePk(string pk)
        {
            if (!Guid.TryParse(pk, out Guid guid))
                return null;

            var filter = _filterBuilder.Eq(item => item.Id, guid);
            return _cargowiseNativeStaffCollection.Find(filter).SingleOrDefault();
        }

        public CargowiseNativeStaff GetNativeStaff(Guid id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            return _cargowiseNativeStaffCollection.Find(filter).SingleOrDefault(); ;
        }
        public CargowiseNativeStaffDto GetNativeStaffJoinModuleTemplate(Guid id)
        {
            var staff = _cargowiseNativeStaffCollection.AsQueryable().FirstOrDefault(s => s.Id == id);
            if (staff == null)
                return null;

            var activeBranch = staff.UserRights.Branches.FirstOrDefault(b => b.Code == staff.BranchActive);
            if (activeBranch == null)
                return null;

            var moduleIds = activeBranch.ModuleAccessList.Select(ma => ma.ModuleTemplateId).Distinct().ToList();
            var modules = _moduleTemplateCollection.AsQueryable()
                             .Where(m => moduleIds.Contains(m.Id))
                             .ToList();
            
            var organizationCollection = staff.Organizations
            .Select(organization => new Organization
            {
                Name = organization.Name,
                Code = organization.Code
            });
            var result = new CargowiseNativeStaffDto
            {
                Id = staff.Id,
                FullName = staff.FullName,
                Email = staff.Email,
                Company = staff.company,
                Organization = organizationCollection,
                Country = staff.Country,
                City = staff.City,
                State = staff.State,
                PostCode = (int)staff.PostCode,
                PhoneNumber = staff.PhoneNumber,
                BranchActive = staff.BranchActive,
                UserRights = new UserRightsDto
                {
                    Roles = new RoleDto
                    {
                        RoleType = staff.UserRights.Role.RoleType.ToString(),
                        Description = staff.UserRights.Role.RoleDescription
                    },
                    Branches = new List<BranchesDto>
                    {
                        new BranchesDto
                        {
                            Code = activeBranch.Code,
                            ModuleAccessList = activeBranch.ModuleAccessList.Select(m => new ModuleAccessDto
                            {
                                ModuleTemplateId = m.ModuleTemplateId,
                                Access = m.Access
                            }).ToList()
                        }
                    }
                },
                LastLogin = staff.LastLogin,
                CreatedAt = staff.CreatedAt,
                UpdatedAt = staff.UpdatedAt,
                DeletedAt = staff.DeletedAt,
                SuspendedAt = staff.SuspendedAt,
                CreatedBy = staff.CreatedBy,
                UpdatedBy = staff.UpdatedBy,
                DeletedBy = staff.DeletedBy,
                IsActive = staff.IsActive,
            };

            return result;

        }


        public CargowiseNativeStaffDto GetNativeStaffWithModuleTemplate(Guid id)
        {

            var staff = _cargowiseNativeStaffCollection.AsQueryable()
                .FirstOrDefault(s => s.Id == id);

            if (staff == null)
                return null;

            var activeBranch = staff.UserRights.Branches
                .FirstOrDefault(b => b.Code == staff.BranchActive);

            if (activeBranch == null)
                return null;

            var moduleTemplateIds = activeBranch.ModuleAccessList?.Select(m => m.ModuleTemplateId)
                .ToList() ?? new List<Guid>();

            var moduleTemplates = _moduleTemplateCollection.AsQueryable()
                .Where(mt => moduleTemplateIds.Contains(mt.Id))
                .ToList();

            var organizationCollection = staff.Organizations
           .Select(organization => new Organization
           {
               Name = organization.Name,
               Code = organization.Code
           });
            var cargoNativeStaff = new CargowiseNativeStaffDto
            {
                Id = staff.Id,
                FullName = staff.FullName,
                Email = staff.Email,
                Organization = organizationCollection,
                Country = staff.Country,
                City = staff.City,
                State = staff.State,
                BranchActive = staff.BranchActive,
                PostCode = (int)staff.PostCode,
                PhoneNumber = staff.PhoneNumber,
                UserRights = new UserRightsDto
                {
                    Roles = new RoleDto
                    {
                        RoleType = staff.UserRights.Role.RoleType.ToString(),
                        Description = staff.UserRights.Role.RoleDescription
                    },
                    Branches = new List<BranchesDto>
                    {
                        new BranchesDto
                        {
                            Code = activeBranch.Code,
                            ModuleAccessList = activeBranch.ModuleAccessList.Select(m => new ModuleAccessDto
                            {
                                ModuleTemplateId = m.ModuleTemplateId,
                                Access = m.Access
                            }).ToList() ?? new List<ModuleAccessDto>()
                        }
                    }
                },
                LastLogin = staff.LastLogin,
                CreatedAt = staff.CreatedAt,
                UpdatedAt = staff.UpdatedAt,
                DeletedAt = staff.DeletedAt,
                SuspendedAt = staff.SuspendedAt,
                CreatedBy = staff.CreatedBy,
                UpdatedBy = staff.UpdatedBy,
                DeletedBy = staff.DeletedBy,
                IsActive = staff.IsActive,
            };

            return cargoNativeStaff;
        }

        public bool UpdateLastLogin(Guid id, DateTime lastLogin)
        {
            var filter = Builders<CargowiseNativeStaff>.Filter.Eq(u => u.Id, id);
            var setData = Builders<CargowiseNativeStaff>.Update.Set(u => u.LastLogin, lastLogin);

            var updateData = _cargowiseNativeStaffCollection.UpdateOne(filter, setData);
            return updateData.IsAcknowledged;
        }
        public IEnumerable<CargowiseNativeStaff> GetNativeStaffs()
        {
            return _cargowiseNativeStaffCollection.Find(new BsonDocument()).ToList();
        }
        public IEnumerable<CargowiseNativeStaff> GetNativeStaffs(string? search, string? status)
        {
            FilterDefinition<CargowiseNativeStaff> filter = Builders<CargowiseNativeStaff>.Filter.Empty;

            if (!string.IsNullOrEmpty(search))
            {
                filter &= Builders<CargowiseNativeStaff>.Filter.Regex(item => item.FullName, new BsonRegularExpression(search, "i"));
            }

            if (!string.IsNullOrEmpty(status))
            {
                if (status.ToLower() == "active") filter &= Builders<CargowiseNativeStaff>.Filter.Where(item => item.IsActive);
                else if (status.ToLower() == "suspended") filter &= Builders<CargowiseNativeStaff>.Filter.Where(item => !item.IsActive);
                
            }

            return _cargowiseNativeStaffCollection.Find(filter).ToList();
        }

        public IEnumerable<dynamic> GetNativeStaffStats(string search)
        {
            var filter = _filterBuilder.Empty;

            // Ambil hasil pengelompokan
            var groupedResults = _cargowiseNativeStaffCollection.Aggregate()
                .Match(filter)
                .Group(u => u.IsActive, ac => new
                {
                    Status = ac.Key ? "Active" : "Suspended",
                    Count = ac.Sum(u => 1)
                })
                .ToList();

            // Hitung total untuk status "All"
            var totalCount = groupedResults.Sum(gr => gr.Count);

            // Tambahkan entri untuk status "All"
            groupedResults.Add(new { Status = "All", Count = totalCount });

            return groupedResults;
        }


        public CargowiseNativeStaff GetStaffByEmail(string email)
        {
            // Escape special regex characters in the email
            string escapedEmail = Regex.Escape(email);  // Escapes special characters like '+', '.', etc.

            var filter1 = _filterBuilder.Regex(item => item.Email, new BsonRegularExpression(new Regex(escapedEmail, RegexOptions.IgnoreCase)));
            var filter = _filterBuilder.And(filter1);
            return _cargowiseNativeStaffCollection.Find(filter).SingleOrDefault();
        }
        public CargowiseNativeStaff CreateNativeStaff(CargowiseNativeStaff nativeStaff)
        {
            _cargowiseNativeStaffCollection.InsertOne(nativeStaff);
            return GetNativeStaff(nativeStaff.Id);
        }
        public CargowiseNativeStaff UpdateNativeStaff(CargowiseNativeStaff nativeStaff)
        {
            var filter = _filterBuilder.Eq(item => item.Id, nativeStaff.Id);
            _cargowiseNativeStaffCollection.ReplaceOne(filter, nativeStaff);
            return GetNativeStaff(nativeStaff.Id);
        }
        public CargowiseNativeStaff GetNativeStaffByPortalEmail(string portalEmail)
        {
            var filter = _filterBuilder.Where(item => item.Email == portalEmail);
            return _cargowiseNativeStaffCollection.Find(filter).SingleOrDefault();
        }
        public bool UpdateStatusStaff(UpdateStatusStaff updateStatusStaff)
        {
            var GetUser = GetNativeStaff(updateStatusStaff.Id);
            GetUser.IsActive = updateStatusStaff.IsActive;
            if (!updateStatusStaff.IsActive)
            {
                GetUser.SuspendedAt = DateTime.UtcNow;
            }
            var updateData = UpdateNativeStaff(GetUser);
            if (updateData != null)
            {
                return true;
            }
            return false;
        }
        public CargowiseNativeStaff ChangeUserRights(CargowiseNativeStaff nativeStaff)
        {
            var filter = _filterBuilder.Eq(item => item.Id, nativeStaff.Id);
            var update = Builders<CargowiseNativeStaff>.Update
                .Set(staff => staff.UserRights.Role, nativeStaff.UserRights.Role);
            _cargowiseNativeStaffCollection.UpdateOne(filter, update);
            return GetNativeStaff(nativeStaff.Id);
        }
        public List<ModuleTemplates> GetModuleTemplates(ModuleTemplateFilterDto filterModule)
        {
            var filter = _filterModuleBuilder.Empty;

            if (filterModule != null && !string.IsNullOrEmpty(filterModule.Role))
            {
                var parsedRole = (RoleType)Enum.Parse(typeof(RoleType), filterModule.Role, ignoreCase: true);
                filter &= ApplyModulePortalFilter(parsedRole);
            }
            if (filterModule != null && !string.IsNullOrEmpty(filterModule.Portal))
            {
                var parsedPortal = (Portal)Enum.Parse(typeof(Portal), filterModule.Portal, ignoreCase: true);
                filter &= _filterModuleBuilder.Where(module => module.PortalAccess.Contains(parsedPortal));
            }
            
            return _moduleTemplateCollection.Find(filter).ToList();
        }

        public List<ModuleTemplates> GetAccessibleModuleByRole(RoleType role)
        {
            var filter = ApplyModulePortalFilter(role);
            return _moduleTemplateCollection.Find(filter).ToList();
        }

        public CargowiseNativeStaff UpdateForgotPasswordStaffData(CargowiseNativeStaff staff)
        {
            var filter = _filterBuilder.Eq(item => item.Id, staff.Id);
            _cargowiseNativeStaffCollection.ReplaceOne(filter, staff);
            return GetNativeStaff(staff.Id);
        }

        public ModuleTemplates GetModuleTemplateByName(string moduleName)
        {
            var filter = _filterModuleBuilder.Eq(item => item.ModuleName, moduleName);
            return _moduleTemplateCollection.Find(filter).SingleOrDefault();
        }

        public CargowiseNativeStaff GetTokenResetPassword(string token)
        {
            var filter = Builders<CargowiseNativeStaff>.Filter.Where(item => item.ResetPassword != null && item.ResetPassword.PasswordResetToken == token);
            return _cargowiseNativeStaffCollection.Find(filter).SingleOrDefault();
        }

        private FilterDefinition<ModuleTemplates> ApplyModulePortalFilter(RoleType role)
        {
            var portalAccess = RoleMapping.PortalRigths(role);
            var filter = _filterModuleBuilder.AnyIn(module => module.PortalAccess, portalAccess);
            return filter;
        }

    }
}
