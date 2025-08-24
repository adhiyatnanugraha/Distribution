using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationController> _logger;
        private AllResponseDto _response = new AllResponseDto();
        private readonly IUriService _iUriService;
        private readonly INativeStaffService _staffService;
        private readonly CurrentStaffHelper _currentStaffHelper;

        public NotificationController(
            ILogger<NotificationController> logger,
            INotificationService notificationService,
            IUriService iUriService,
            INativeStaffService staffService,
            CurrentStaffHelper currentStaffHelper)
        {
            _notificationService = notificationService;
            _logger = logger;
            _iUriService = iUriService;
            _staffService = staffService;
            _currentStaffHelper = currentStaffHelper;
        }

        [HttpGet("ReadNotifications/{notificationId}")]
        [Authorize]
        public IActionResult ReadNotification(Guid notificationId)
        {
            _response.IsSuccess = true;
            _response.Message = "success updated data";
            try
            {
                _notificationService.readNotification(notificationId);
                _logger.LogInformation(_response.Message);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                var response = new AllResponseDto() { Message = e.Message };
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            return Ok(_response);
        }

        [HttpGet("ReadNotifications")]
        [Authorize]
        public IActionResult ReadNotifications()
        {
            _response.IsSuccess = true;
            _response.Message = "success updated data";
            try
            {
                var currentStaff = _currentStaffHelper.GetCurrentUser();
                CargowiseNativeStaff cUser = _staffService.GetNativeStaff(currentStaff.Id);
                _notificationService.readNotifications(cUser.Id);
                _logger.LogInformation(_response.Message);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                var response = new AllResponseDto() { Message = e.Message };
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            return Ok(_response);
        }

        [HttpGet()]
        [Authorize]
        public IActionResult Notifications([FromQuery] PaginationFilterDto filter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(50);
            try
            {
                var currentStaff = _currentStaffHelper.GetCurrentUser();
                CargowiseNativeStaff cUser = _staffService.GetNativeStaff(currentStaff.Id);
                IEnumerable<Notification> data = _notificationService.GetNotifications(cUser.Id);
                List<Notification> pagedData = data.Skip((number - 1) * page).Take(page).ToList();
                int indexStart = ((number - 1) * page) + 1;
                int indexEnd = indexStart + pagedData.Count - 1;
                int totalRecords = data.Count();
                PagedResponseDto<List<Notification>> pagedReponse = PaginationHelper.CreatePagedReponse<Notification>(pagedData, validFilter, totalRecords, _iUriService, route, filter.Search, indexStart, indexEnd);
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
    }
}
