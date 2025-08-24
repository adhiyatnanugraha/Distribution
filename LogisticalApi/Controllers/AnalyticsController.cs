using LogisticalApi.Dtos;
using LogisticalApi.Helpers;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.IAnalytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : Controller
    {
        private readonly IVolumeService _volumeService;
        private readonly IPerformanceService _performanceService;
        private readonly ILogger<AnalyticsController> _logger;
        private readonly IUriService _iUriService;
        private readonly CurrentStaffHelper _currentStaffHelper;
        private AllResponseDto _response = new AllResponseDto();
        private readonly IUserActivityService _userActivityService;

        public AnalyticsController(
            IVolumeService volumeService,
            IPerformanceService performanceService,
            IUriService iUriService,
            IMinioService minioService,
            CurrentStaffHelper currentStaffHelper,
            IUserActivityService userActivityService)
        {
            _volumeService = volumeService;
            _iUriService = iUriService;
            _userActivityService = userActivityService;
            _currentStaffHelper = currentStaffHelper;
            _performanceService = performanceService;
        }

        [HttpGet("Volume")]
        [Authorize]
        public async Task<IActionResult> GetVolumeCount([FromQuery] VolumeFilterDto volumeFilter)
        {
            try
            {
                var staff = _currentStaffHelper.GetCurrentUser();
                var volume = await _volumeService.GetTotalVolumeByTransportMode(staff, volumeFilter);
                _response.Data = volume;
                _response.IsSuccess = true;
                _response.Message = "Successfully get volume data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Volume/Transport")]
        [Authorize]
        public async Task<IActionResult> GetVolumeCountByTransportMode([FromQuery]VolumeFilterDto volumeFilter, string transportMode) 
        {
            try
            {
                var staff = _currentStaffHelper.GetCurrentUser();
                var volume = await _volumeService.GetVolumeByTransportMode(staff, volumeFilter, transportMode);
                _response.Data = volume;
                _response.IsSuccess = true;
                _response.Message = "Successfully get volume data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/ShipmentStatus")]
        [Authorize]
        public async Task<IActionResult> GetShipmentPerfomanceStatus([FromQuery] PerformanceFilterDto performanceFilter)
        {
            try
            {
                var performance = await _performanceService.ShipmentPerformanceStatus(performanceFilter);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/TransitTimeRouteGroup")]
        [Authorize]
        public async Task<IActionResult> GetTransitTimeRouteGroup([FromQuery] PerformanceFilterDto performanceFilter)
        {
            try
            {
                var performance = await _performanceService.GetTransitTimeRouteGroup(performanceFilter);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/MonthlyDelayed")]
        [Authorize]
        public async Task<IActionResult> GetMonthlyDelayedShipment([FromQuery] PerformanceFilterDto performanceFilter)
        {
            try
            {
                var performance = await _performanceService.MonthlyDelayedShipment(performanceFilter);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/PerformanceByPorts")]
        [Authorize]
        public async Task<IActionResult> GetShipmentByPerformancePorts([FromQuery] PerformanceFilterDto performanceFilter)
        {
            try
            {
                var performance = await _performanceService.ShipmentPerformanceByPorts(performanceFilter);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }
        [HttpGet("Performance/PerformanceByRoutes")]
        [Authorize]
        public async Task<IActionResult> GetShipmentByPerformanceRoutes([FromQuery] PerformanceFilterDto performanceFilter)
        {
            try
            {
                var performance = await _performanceService.ShipmentPerformanceByRoutes(performanceFilter);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }
        [HttpGet("Performance/MilestoneGroupDayRange")]
        [Authorize]
        public async Task<IActionResult> GetMilestoneGroupPort([FromQuery] PerformanceFilterDto performanceFilter, string CurrencyCode)
        {
            try
            {
                var performance = await _performanceService.GetPortRouteCountDayRange(performanceFilter);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }
        [HttpGet("Performance/ShipmentTransitTime")]
        [Authorize]
        public async Task<IActionResult> GetShipmentTransitTime([FromQuery] PerformanceFilterDto performanceFilter)
        {
            try
            {
                var performance = await _performanceService.TotalShipmentTransitTime(performanceFilter);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/ShipmentTransitTimeByPort")]
        [Authorize]
        public async Task<IActionResult> GetShipmentTransitTimeByPort([FromQuery] PerformanceFilterDto performanceFilter)
        {
            try
            {
                var performance = await _performanceService.ShipmentTransitTimeByPorts(performanceFilter);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }
        [HttpGet("Performance/ShipmentTransitTimeByRoutes")]
        [Authorize]
        public async Task<IActionResult> GetShipmentTransitTimeByRoutes([FromQuery] PerformanceFilterDto performanceFilter)
        {
            try
            {
                var performance = await _performanceService.ShipmentTransitTimeByRoutes(performanceFilter);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get routes data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/ShipmentTransitRecordedByModes")]
        [Authorize]
        public async Task<IActionResult> GetShipmentTransitRecordedByModes([FromQuery] PerformanceFilterDto performanceFilter)
        {
            try
            {
                var performance = await _performanceService.ShipmentTransitRecordedByModes(performanceFilter);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/TotalCostByModes")]
        [Authorize]
        public async Task<IActionResult> GetTotalCostByModes([FromQuery] PerformanceFilterDto performanceFilter, string CurrencyCode)
        {
            try
            {
                var performance = await _performanceService.TotalCostByModes(performanceFilter, CurrencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/TotalMonthlyCost")]
        [Authorize]
        public async Task<IActionResult> GetTotalMonthlyCost([FromQuery] PerformanceFilterDto performanceFilter, string CurrencyCode)
        {
            try
            {
                var performance = await _performanceService.MonthlyTotalCost(performanceFilter, CurrencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/PortCharges")]
        [Authorize]
        public async Task<IActionResult> GetPortCharges([FromQuery] PerformanceFilterDto performanceFilter, string CurrencyCode)
        {
            try
            {
                var performance = await _performanceService.PortCharges(performanceFilter, CurrencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get volume data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/TotalCostByPorts")]
        [Authorize]
        public async Task<IActionResult> GetTotalCostByPort([FromQuery] PerformanceFilterDto performanceFilter, string CurrencyCode)
        {
            try
            {
                var performance = await _performanceService.TotalCostByPorts(performanceFilter, CurrencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get cost by ports data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Performance/TotalCostByRoutes")]
        [Authorize]
        public async Task<IActionResult> GetTotalCostByRoute([FromQuery] PerformanceFilterDto performanceFilter, string CurrencyCode)
        {
            try
            {
                var performance = await _performanceService.TotalCostByRoutes(performanceFilter, CurrencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get performance data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get cost by routes data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }
    }
}
