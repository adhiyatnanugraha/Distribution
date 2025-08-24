using CargowiseLibrary.NativeStaff;
using LogisticalApi.Dtos;
using LogisticalApi.Services.Interface.IControlTower;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ControlTowerController : Controller
    {
        private readonly IOverviewService _overViewService;
        private readonly ITradeLanesService _tradeLanesService;
        private readonly IControlTowerCustomerService _customerService;
        private readonly IControlTowerFinanceService _financeService;
        private readonly ISalesService _salesService;
        private AllResponseDto _response = new AllResponseDto();

        public ControlTowerController(IOverviewService overViewService, ITradeLanesService tradeLanesService,
        IControlTowerCustomerService customerService, ISalesService salesService,IControlTowerFinanceService financeService)
        {
            _overViewService = overViewService;
            _tradeLanesService = tradeLanesService;
            _customerService = customerService;
            _salesService = salesService;
            _financeService = financeService;
        }

        [HttpGet("Overview/RelatedKeyFigure")]
        [Authorize]
        public async Task<IActionResult> GetRelatedKeyFigure([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter,
            [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _overViewService.GetRelatedKeyFigure(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully get Related Key Figure data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed get Related Key Figure data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Overview/Customer")]
        [Authorize]
        public async Task<IActionResult> GetCustomer([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _overViewService.GetCustomer(controlTowerFilter, performanceFilter, countryCode,currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Overview/Branch")]
        [Authorize]
        public async Task<IActionResult> GetBranch([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter,[FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _overViewService.GetBranch(controlTowerFilter, performanceFilter, countryCode,currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Overview/Agent")]
        [Authorize]
        public async Task<IActionResult> GetAgent([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _overViewService.GetAgent(controlTowerFilter, performanceFilter, countryCode, currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Overview/Customer-History-Development")]
        [Authorize]
        public async Task<IActionResult> GetCustHistoryDevelopment([FromQuery] PerformanceFilterDto performanceFilter,
        [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string companyName, [FromQuery] string currency)
        {
            try
            {
                var performance = await _overViewService.GetHistoryDevelopmentByCustomer(controlTowerFilter, performanceFilter, countryCode, companyName, currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Overview/Branch-History-Development")]
        [Authorize]
        public async Task<IActionResult> GetBranchHistoryDevelopment([FromQuery] PerformanceFilterDto performanceFilter,
        [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string branchCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _overViewService.GetHistoryDevelopmentByBranch(controlTowerFilter, performanceFilter, countryCode, branchCode,currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Overview/Agent-History-Development")]
        [Authorize]
        public async Task<IActionResult> GetAgentHistoryDevelopment([FromQuery] PerformanceFilterDto performanceFilter,
        [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string agentName,[FromQuery] string currency)
        {
            try
            {
                var performance = await _overViewService.GetHistoryDevelopmentByAgent(controlTowerFilter, performanceFilter,
                countryCode, agentName,currency);

                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Overview/Agent-History-Split")]
        [Authorize]
        public async Task<IActionResult> GetAgentHistorySplit([FromQuery] PerformanceFilterDto performanceFilter,
        [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string agentName,[FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _overViewService.GetAgentHistorySplit(controlTowerFilter, 
                performanceFilter,countryCode,agentName,currency);

                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }


        [HttpGet("TradeLanes/Countries-History-Development")]
        [Authorize]
        public async Task<IActionResult> GetCountriesHistoryDevelopment([FromQuery] PerformanceFilterDto performanceFilter,
        [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryName, [FromQuery] string countryCode, [FromQuery] string? currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetHistoryDevelopmentByCountries(controlTowerFilter, performanceFilter, countryName, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }


        [HttpGet("TradeLanes/Port-History-Development")]
        [Authorize]
        public async Task<IActionResult> GetPortHistoryDevelopment([FromQuery] PerformanceFilterDto performanceFilter,
        [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string portName, [FromQuery] string countryCode, [FromQuery] string? currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetHistoryDevelopmentByPort(controlTowerFilter, performanceFilter, portName, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("TradeLanes/Lane-History-Development")]
        [Authorize]
        public async Task<IActionResult> GetLaneHistoryDevelopment([FromQuery] PerformanceFilterDto performanceFilter,
     [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string laneName, [FromQuery] string countryCode, [FromQuery] string? currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetHistoryDevelopmentByLane(controlTowerFilter, performanceFilter, laneName, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Overview/Customer-History-Split")]
        [Authorize]
        public async Task<IActionResult> GetCustHistorySplit([FromQuery] PerformanceFilterDto performanceFilter,
        [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string custName,[FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _overViewService.GetCustHistorySplit(controlTowerFilter, 
                performanceFilter,countryCode,custName,currency);

                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }


        [HttpGet("TradeLanes/Country")]
        [Authorize]
        public async Task<IActionResult> GetCountry([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetCountry(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("TradeLanes/Port")]
        [Authorize]
        public async Task<IActionResult> GetPort([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetPort(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }


        [HttpGet("TradeLanes/Lane")]
        [Authorize]
        public async Task<IActionResult> GetLane([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetLane(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Overview/Branch-History-Split")]
        [Authorize]
        public async Task<IActionResult> GetBranchHistorySplit([FromQuery] PerformanceFilterDto performanceFilter,
        [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string branchCode,[FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _overViewService.GetBranchHistorySplit(controlTowerFilter, 
                performanceFilter,countryCode,branchCode,currency);

                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }


        [HttpGet("TradeLanes/Carrier")]
        [Authorize]
        public async Task<IActionResult> GetCarrier([FromQuery] PerformanceFilterDto performanceFilter,
            [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetTradeLanesCarrier(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }
        
        [HttpGet("TradeLanes/Country-History-Split")]
        [Authorize]
        public async Task<IActionResult> GetTradeLanesHistorySplitByCountry([FromQuery] PerformanceFilterDto performanceFilter,
            [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryName, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetTradeLanesHistorySplitByCountry(controlTowerFilter, performanceFilter, countryName, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("TradeLanes/Port-History-Split")]
        [Authorize]
        public async Task<IActionResult> GetTradeLanesHistorySplitByPort([FromQuery] PerformanceFilterDto performanceFilter,
            [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string portName, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetTradeLanesHistorySplitByPort(controlTowerFilter, performanceFilter, portName, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("TradeLanes/Lanes-History-Split")]
        [Authorize]
        public async Task<IActionResult> GetTradeLanesHistorySplitByLanes([FromQuery] PerformanceFilterDto performanceFilter,
            [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string regionName, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetTradeLanesHistorySplitByLanes(controlTowerFilter, performanceFilter, regionName, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Customer/Organization")]
        [Authorize]
        public async Task<IActionResult> GetCustomerOverallValue([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter,[FromQuery] string currency,[FromQuery] string countryCode)
        {
            try
            {
                var performance = await _customerService.GetCustomerOverallValue(controlTowerFilter, performanceFilter,currency,countryCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("TradeLanes/Region")]
        [Authorize]
        public async Task<IActionResult> GetRegion([FromQuery] PerformanceFilterDto performanceFilter,
            [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _tradeLanesService.GetTradeLanesRegion(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Customer/Org-History-Development")]
        [Authorize]
        public async Task<IActionResult> GetCustomerOrgHistoryDevelopment([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter, 
        [FromQuery] string orgName,[FromQuery] string currency,[FromQuery] string countryCode)
        {
            try
            {
                var performance = await _customerService.GetCustomerOrgHistoryValue(controlTowerFilter, performanceFilter,countryCode, orgName,currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }


        [HttpGet("Sales/Sales")]
        [Authorize]
        public async Task<IActionResult> GetSales([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _salesService.GetSales(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }


        [HttpGet("Sales/Sales-Org")]
        [Authorize]
        public async Task<IActionResult> GetSalesOrg([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _salesService.GetSalesOrg(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Sales/Sales-History-Development")]
        [Authorize]
        public async Task<IActionResult> GetSalesHistoryDevelopment([FromQuery] PerformanceFilterDto performanceFilter,
     [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string salesStaffName, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _salesService.GetHistoryDevelopmentBySales(controlTowerFilter, performanceFilter, salesStaffName, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Sales/Sales-Org-History-Development")]
        [Authorize]
        public async Task<IActionResult> GetSalesOrgHistoryDevelopment([FromQuery] PerformanceFilterDto performanceFilter,
    [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string salesOrgName, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _salesService.GetHistoryDevelopmentBySalesOrg(controlTowerFilter, performanceFilter, salesOrgName, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Sales/Overall-Sales")]
        [Authorize]
        public async Task<IActionResult> GetOverallSales([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _salesService.GetOverallSales(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Sales/Overall-Sales-Org")]
        [Authorize]
        public async Task<IActionResult> GetOverallSalesOrg([FromQuery] PerformanceFilterDto performanceFilter, [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _salesService.GetOverallSalesOrg(controlTowerFilter, performanceFilter, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Sales/Sales-Staff-History-Split")]
        [Authorize]
        public async Task<IActionResult> GetHistorySplitBySalesStaff([FromQuery] PerformanceFilterDto performanceFilter,
           [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string salesStaffName, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _salesService.GetHistorySplitBySalesStaff(controlTowerFilter, performanceFilter, salesStaffName, countryCode, currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Sales/Sales-Org-History-Split")]
        [Authorize]
        public async Task<IActionResult> GetHistorySplitBySalesOrg([FromQuery] PerformanceFilterDto performanceFilter,
         [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string salesOrgName, [FromQuery] string countryCode, [FromQuery] string currencyCode)
        {
            try
            {
                var performance = await _salesService.GetHistorySplitBySalesOrg(controlTowerFilter, performanceFilter, salesOrgName, countryCode , currencyCode);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Customer/Org-History-Split")]
        [Authorize]
        public async Task<IActionResult> GetCustomerOrgHistorySplit([FromQuery] PerformanceFilterDto performanceFilter,
         [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string orgName, [FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _customerService.GetCustomerOrgHistorySplit(controlTowerFilter, performanceFilter,orgName, countryCode,currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }
        [HttpGet("Finance/Outstanding-Invoices")]
        [Authorize]
        public async Task<IActionResult> GetFinOutstandingInvoices([FromQuery] PerformanceFilterDto performanceFilter,
         [FromQuery] ControlTowerFilterDto? controlTowerFilter, [FromQuery] string date,[FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _financeService.GetOutstandingInvoices(controlTowerFilter, performanceFilter,date,countryCode,currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Finance/Profit-And-Loss")]
        [Authorize]
        public async Task<IActionResult> GetFinProfitAndLoss([FromQuery] PerformanceFilterDto performanceFilter,
         [FromQuery] ControlTowerFilterDto? controlTowerFilter,[FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _financeService.GetProfitAndLoss(controlTowerFilter, performanceFilter,countryCode,currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Finance/Credit-Limit")]
        [Authorize]
        public async Task<IActionResult> GetFinCreditLimit([FromQuery] PerformanceFilterDto performanceFilter,
         [FromQuery] ControlTowerFilterDto? controlTowerFilter,[FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _financeService.GetCreditLimit(controlTowerFilter, performanceFilter,countryCode,currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Finance/Average-Monthly")]
        [Authorize]
        public async Task<IActionResult> GetFinAvgMonthly([FromQuery] PerformanceFilterDto performanceFilter,
         [FromQuery] ControlTowerFilterDto? controlTowerFilter,[FromQuery] string countryCode,[FromQuery] string currency)
        {
            try
            {
                var performance = await _financeService.GetAvgMonthly(controlTowerFilter, performanceFilter,countryCode,currency);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }

        [HttpGet("Finance/History-Development")]
        [Authorize]
        public async Task<IActionResult> GetFinHistoryDevelopment([FromQuery] PerformanceFilterDto performanceFilter,
         [FromQuery] ControlTowerFilterDto? controlTowerFilter,[FromQuery] string countryCode,[FromQuery] string currency,[FromQuery] string searchKey)
        {
            try
            {
                if (searchKey.ToLower().Equals("gp"))
                    return Ok();

                if (searchKey.ToLower().Equals("net profit"))
                    return Ok();

                var performance = await _financeService.GetHistoryDevelopment(controlTowerFilter, performanceFilter,countryCode,currency,searchKey);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }
        [HttpGet("Finance/History-Split")]
        [Authorize]
        public async Task<IActionResult> GetFinHistorySplit([FromQuery] PerformanceFilterDto performanceFilter,
         [FromQuery] ControlTowerFilterDto? controlTowerFilter,[FromQuery] string countryCode,[FromQuery] string currency,[FromQuery] string searchKey)
        {
            try
            {
                if (searchKey.ToLower().Equals("gp"))
                    return Ok();

                if (searchKey.ToLower().Equals("net profit"))
                    return Ok();
                    
                var performance = await _financeService.GetHistorySplit(controlTowerFilter, performanceFilter,countryCode,currency,searchKey);
                _response.Data = performance;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieve data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = "Failed retrieve data";
                return StatusCode(StatusCodes.Status500InternalServerError, $"{_response.Message}\n {ex.Message}");
            }
        }
    }
}
