using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Email;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Dtos.Staff;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using LogisticalApi.Services.Staff;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly INativeStaffService _staffService;
        private readonly ILogger<StaffController> _logger;
        private readonly IUriService _iUriService;
        private readonly CurrentStaffHelper _currentStaffHelper;
        private readonly IMailgunService MailgunService;
        private readonly IUserActivityService _userActivityService;

        public StaffController(
            ILogger<StaffController> logger, 
            INativeStaffService staffService, 
            IUriService iUriService, 
            CurrentStaffHelper currentStaffHelper, 
            IMailgunService mailgunService, 
            IUserActivityService userActivityService,
            RoleMapping roleMapping
            )
        {
            _staffService = staffService;
            _logger = logger;
            _iUriService = iUriService;
            _currentStaffHelper = currentStaffHelper;
            MailgunService = mailgunService;
            _userActivityService = userActivityService;
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetStaffs([FromQuery] PaginationFilterDto paginationFilter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(paginationFilter.PageNumber, paginationFilter.PageSize);
            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = 50;
            try
            {
                IEnumerable<CargowiseNativeStaff> data = _staffService.GetNativeStaffs(paginationFilter.Search, paginationFilter.Status);
                var statsIn = new[] {
                    new { Status = "Active", Count = 0},
                    new { Status = "Suspended", Count = 0 },
                    new { Status = "All", Count = 0}
                    };
                var statsAct = _staffService.GetNativeStaffStats(paginationFilter.Search);
                var stats = statsAct.Concat(statsIn).DistinctBy(p => p.Status);

                List<CargowiseNativeStaff> pagedData = data.Skip((number - 1) * page).Take(page).ToList();
                int indexStart = ((number - 1) * page) + 1;
                int indexEnd = indexStart + pagedData.Count - 1;
                int totalRecords = data.Count();
                PagedResponseDto<List<CargowiseNativeStaff>> pagedReponse = PaginationHelper.CreatePagedReponse<CargowiseNativeStaff>(pagedData, new { Stats = stats }, validFilter, totalRecords, _iUriService, route, paginationFilter.Search, indexStart, indexEnd);
                return Ok(pagedReponse);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                var response = new AllResponseDto() { Message = e.Message };
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
        

        [HttpGet("current-staff")]
        [Authorize]
        public IActionResult GetCurrentStaff()
        {
            var response = new AllResponseDto();
            var currentStaff = _currentStaffHelper.GetCurrentUser();
            try
            {
                var data = _staffService.GetNativeStaffJoinModuleTemplate(currentStaff.Id);
                response.Data = data;
                response.IsSuccess = true;
                response.Message = "Successfully retrieve the current staff data";
                return Ok(response);
            }

            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult Get(Guid id)
        {
            var response = new AllResponseDto();
            try
            {
                var user = _staffService.GetNativeStaffJoinModuleTemplate(id);
                if (user != null)
                {
                    response.Data = user;
                    response.IsSuccess = true;
                    response.Message = "Successfully retrieve the staff data by id";
                }
                else response.Message = "The Staff ID does not in your company";
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        /// <summary>
        /// Gets a paginated list of staff.
        /// </summary>
        /// <param name="filterModule">Pagination and search filter.</param>
        /// <returns>Paged list of staff.</returns>
        [HttpGet("ModuleTemplates")]
        [Authorize]
        public IActionResult GetModuleTemplates([FromQuery] ModuleTemplateFilterDto filterModule)
        {
            var response = new AllResponseDto();
            try
            {
                var moduleList = _staffService.GetModuleTemplates(filterModule);
                response.Data = moduleList;
                response.IsSuccess = true;
                response.Message = "Successfully retrieve the staff module list";
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpGet("AccessiblePortal")]
        [Authorize]
        public IActionResult GetPortalAccess([FromQuery] string role)
        {
            var response = new AllResponseDto();
            try
            {
                var parsedRole = (RoleType)Enum.Parse(typeof(RoleType), role, ignoreCase: true);
                var portalList = RoleMapping.PortalRigths(parsedRole);
                response.Data = portalList;
                response.IsSuccess = true;
                response.Message = "Successfully retrieve the staff portal list";
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpGet("DefaultAdminData")]
        [Authorize]
        public async Task<IActionResult> GetModuleTemplates(Guid staffId)
        {
            var response = new AllResponseDto();
            try
            {
                var data = await _staffService.GetAdminBranchAsync(staffId);
                response.Data = data;
                response.IsSuccess = true;
                response.Message = "Successfully retrieve the staff default data";
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Management")]

        public IActionResult CreateNativeStaff([FromBody] CreateStaffRequestDto postCreate)
        {
            var response = new AllResponseDto() { Message = "Username Or Email Exist" };
            try
            {
                var currentStaff = _currentStaffHelper.GetCurrentUser();
                if (!Enum.TryParse<RoleType>(currentStaff.Role, out var currentRoleEnum))
                {
                    response.Message = $"Invalid role: {currentStaff.Role}";
                }

                if (!RoleMapping.CanCreate(
                        currentRoleEnum,
                        (RoleType)Enum.Parse(typeof(RoleType), postCreate.UserRights.Roles.RoleType, ignoreCase: true)))
                {
                    response.Message = $"{currentRoleEnum} does not have access to create role {postCreate.UserRights.Roles.RoleType.ToString()}";
                }

                var checkLoginAndEmail = _staffService.GetNativeStaffByPortalEmail(postCreate.Email);
                if (checkLoginAndEmail is null)
                {
                    var staff = _staffService.CreateNativeStaff(postCreate, currentStaff);

                    var emailDto = new SendMailgunDto()
                    {
                        Email = staff.Email,
                        FullName = staff.FullName,
                        MailType = "welcomeUser",
                        Token = GeneratePasswordResetToken(staff.Email)
                    };
                    MailgunService.SendMailgun(emailDto,staff.UserRights.Role.RoleType.ToString());

                    response.Data = staff.AsDto();
                    response.IsSuccess = true;
                    response.Message = "Successfully created account";
                    _userActivityService.CreateUserActivityForCurrentUser("User", "Data Changes", "Create User");
                    return Ok(response);
                }
                return UnprocessableEntity(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
        private string GeneratePasswordResetToken(string email)
        {
            // Generate token logic here - bisa menggunakan JWT atau GUID
            var token = Guid.NewGuid().ToString();
            // Simpan token ke database dengan expiry time
            return token;
        }


        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public IActionResult FrogotPassword(string email)
        {
            var response = new AllResponseDto() { Message = "Username Or Email Exist" };
            try
            {

                var user = _staffService.UpdateForgotPasswordStaffData(email);

                string MailType = "forgotPassword";
                SendMailgunDto mailgun = new SendMailgunDto()
                {
                    Email = user.Email,
                    FullName = user.FullName,
                    MailType = MailType,
                    Token = user.ResetPassword.PasswordResetToken
                };
                MailgunService.SendMailgun(mailgun, user.UserRights.Role.RoleType.ToString());
                response.Data = user.ResetPassword.AsDto();
                response.IsSuccess = true;
                response.Message = "Token created";

                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public IActionResult ResetPassword([FromBody] ResetPasswordDto resetPassword)
        {
            var response = new AllResponseDto() { Message = "Username Or Email Exist" };
            try
            {
                var user = _staffService.ResetPasswordRequest(resetPassword);
                if (user.ResetPassword == null)
                {
                    response.Message = "Token is not set!";
                    response.IsSuccess = false;
                    return BadRequest(response);
                }
                if (!user.ResetPassword.isTokenValid)
                {
                    response.Message = "Token is invalid!";
                    response.IsSuccess = false;
                    return BadRequest(response);
                }
                response.Data = user.AsDto();
                response.IsSuccess = true;
                response.Message = "Successfully reset password";

                _userActivityService.CreateUserActivityForUser("User", "Data Changes", "Reset password", user);

                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPut]
        [Authorize]
        public IActionResult UpdateNativeStaff([FromBody] UpdateDataStaffRequestDto updateStaff)
        {
            var response = new AllResponseDto() { Message = "Can't Update Data" };
            try
            {
                var currentStaff = _currentStaffHelper.GetCurrentUser();
                var getStaffById = _staffService.GetNativeStaffWithModuleTemplate(currentStaff.Id);

                var staff = _staffService.UpdateNativeStaff(updateStaff, currentStaff);
                response.Data = staff.AsDto() ?? null;
                response.IsSuccess = staff != null ? true : false;
                response.Message = staff != null ? "Successfully updated account" : "User Not Found";
                _userActivityService.CreateUserActivityForCurrentUser("User", "Data Changes", "Update User");
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPut("update-status")]
        [Authorize]
        public IActionResult UpdateStaffStatus([FromBody] UpdateStatusStaff updateStatusStaff )
        {
            var response = new AllResponseDto() { Message = "You do not gave an access to unsuspend this user" };
            try
            {
                var updateStaff = _staffService.UpdateStatusStaff(updateStatusStaff);
                if (!updateStaff)
                    return BadRequest(new AllResponseDto()
                    {
                        Message = "User failed successfully"
                    });
                response.Data = updateStatusStaff.Id;
                response.IsSuccess = true;
                response.Message = "User updated successfully";

                var descriptionActivity = updateStatusStaff.IsActive ? "Unsuspend user" : "Suspend user";
                _userActivityService.CreateUserActivityForCurrentUser("User", "Data Changes", descriptionActivity);
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

        }

        [HttpPut("switch-branch")]
        [Authorize]
        public IActionResult SwitchBranch([FromBody] SwitchBranchDto switchBranch)
        {
            var response = new AllResponseDto();
            try
            {
                var currentStaff = _currentStaffHelper.GetCurrentUser();
                var success = _staffService.SwitchBranch(currentStaff.Id, switchBranch.BranchCode);

                if (!success)
                {
                    response.Message = "Failed to switch branch. Staff not found or invalid branch code.";
                    response.IsSuccess = false;
                    return BadRequest(response);
                }
                response.IsSuccess = true;
                response.Message = "Successfully switched branch";
                response.Data = new { BranchActive = switchBranch.BranchCode };
                _userActivityService.CreateUserActivityForCurrentUser("User", "Data Changes", "Switch Branch");
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpGet("{id}/activities")]
        [Authorize]
        public IActionResult Activities([FromQuery] PaginationFilterDto filter, Guid id)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(50);

            try
            {
                IEnumerable<UserActivity> data = _userActivityService.GetGetUserActivityByUsers(id);
                List<UserActivity> pagedData = data.Skip((number - 1) * page).Take(page).ToList();
                int indexStart = ((number - 1) * page) + 1;
                int indexEnd = indexStart + pagedData.Count - 1;
                int totalRecords = data.Count();
                PagedResponseDto<List<UserActivity>> pagedReponse = PaginationHelper.CreatePagedReponse<UserActivity>(pagedData, validFilter, totalRecords, _iUriService, route, filter.Search, indexStart, indexEnd);
                return Ok(pagedReponse);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                var response = new AllResponseDto() { Message = e.Message };
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpGet("Listbranch")]
        [Authorize]
        public IActionResult GetBranchList()
        {
            var response = new AllResponseDto();
            try
            {
                var currentStaff = _currentStaffHelper.GetCurrentUser();
                var data = _staffService.GetBranchList(currentStaff.Id);
                response.Data = data;
                response.IsSuccess = true;
                response.Message = "Successfully retrieve the branch list";
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}
