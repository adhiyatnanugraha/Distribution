using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Services;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.IGlobalFunction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoglinesMetadataController : Controller
    {
        private readonly IMetadataService _metadataService;
        private readonly ILogger<UniversalShipmentController> _logger;
        private readonly IUriService _iUriService;
        private readonly CurrentStaffHelper _currentStaffHelper;
        private AllResponseDto _response = new AllResponseDto();
        public LoglinesMetadataController(
            ILogger<UniversalShipmentController> logger,
            IMetadataService metadataService,
            IUriService iUriService,
            CurrentStaffHelper currentStaffHelper
        )
        {
            _logger = logger;
            _metadataService = metadataService;
            _iUriService = iUriService;
            _currentStaffHelper = currentStaffHelper;
        }
        [HttpGet("Currency")]
        [Authorize]
        public IActionResult GetCurrency(string? currency)
        {
            try
            {
                var currencies = _metadataService.GetCurrency(currency);
                _response.IsSuccess = true;
                _response.Data = currencies;
                _response.Message = "Successfully get currencies data!";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }


        }

        [HttpGet("Branch")]
        [Authorize]
        public IActionResult GetBranch(string? branch)
        {
            try
            {
                var branches = _metadataService.GetBranch(branch);

                // if (branches != null)
                // {
                //     branches = branches.Where(b => !excludeBranchCodes.Contains(b.BranchCode)).ToList();
                // }
                _response.IsSuccess = true;
                _response.Data = branches ?? new List<BranchMetadata>();
                _response.Message = "Successfully get branches data!";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }


        [HttpGet("EmailByBranch")]
        [Authorize]
        public IActionResult GetEmailBranch(string? branch)
        {
            try
            {
                var emails = _metadataService.GetBranchEmailAddress(branch);

                _response.IsSuccess = true;
                _response.Data = emails;
                _response.Message = "Successfully get emails data!";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("Port")]
        [Authorize]
        public IActionResult GetPort(string? port)
        {
            try
            {
                var ports = _metadataService.GetPort(port);
                _response.IsSuccess = true;
                _response.Data = ports;
                _response.Message = "Successfully get ports data!";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("Country")]
        [Authorize]
        public IActionResult GetCountry([FromQuery] PaginationFilterDto filter)
        {
            try
            {
                var countries = _metadataService.GetCountry(filter).ToList();
                _response.IsSuccess = true;
                _response.Data = countries;
                _response.Message = "Successfully get countries data!";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("State")]
        [Authorize]
        public IActionResult GetStates([FromQuery] PaginationFilterDto filter)
        {
            try
            {
                var countries = _metadataService.GetStates(filter).ToList();
                _response.IsSuccess = true;
                _response.Data = countries;
                _response.Message = "Successfully get states data!";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("ConsigneeConsignor")]
        [Authorize]
        public IActionResult GetConsigneeConsignor(string? company)
        {
            try
            {
                var companies = _metadataService.GetConsigneeConsignor(company);
                _response.IsSuccess = true;
                _response.Data = companies;
                _response.Message = "Successfully get companies data!";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("ContainerMode")]
        [Authorize]
        public IActionResult GetContainerMode(string? container, string? transportMode)
        {
            try
            {
                var containers = _metadataService.GetContainerMode(container, transportMode);
                _response.IsSuccess = true;
                _response.Data = containers;
                _response.Message = "Successfully get container data!";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("DocumentType")]
        [Authorize]
        public IActionResult GetDocumentType(string? type = "")
        {
            try
            {
                var containers = _metadataService.GetDocumentType(type);
                _response.IsSuccess = true;
                _response.Data = containers;
                _response.Message = "Successfully get container data!";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("ListBranchOrg")]
        public IActionResult GetMainOfficeOrganizations( string? branch)
        {
            try
            {
                var organizations = _metadataService.GetBranchOrg(branch);
                _response.IsSuccess = true;
                _response.Data = organizations;
                _response.Message = "Successfully retrieved organizations with main office address.";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }
    }
}
