using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models.Settings;
using LogisticalApi.Services;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Diagnostics;

namespace LogisticalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganizationController : ControllerBase
    {
        private readonly INativeOrganizationService _nativeOrganizationService;
        private readonly IUriService _iUriService;
        private readonly ILogger<OrganizationController> _logger;

        public OrganizationController(INativeOrganizationService nativeOrganizationService, ILogger<OrganizationController> logger, IUriService iUriService)
        {
            _nativeOrganizationService = nativeOrganizationService;
            _iUriService = iUriService;
            _logger = logger;
        }
        // GET: api/<UnlocoController>
        [HttpGet("/detail")]
        [Authorize]
        public IActionResult GetDetailed([FromQuery] PaginationFilterDto filter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(50);

            List<CargowiseNativeOrganizationDto> pagedData;
            int totalRecords;

            if (string.IsNullOrEmpty(filter.Search))
            {
                pagedData = _nativeOrganizationService.GetNativeOrganizations().Skip((number - 1) * page)
               .Take(page).Select(sum => sum.AsDto()).ToList();

                totalRecords = _nativeOrganizationService.GetNativeOrganizations().Select(sum => sum.AsDto()).Count();

            }
            else
            {
                pagedData = _nativeOrganizationService.GetNativeOrganizationsSearch(filter.Search).Skip((number - 1) * page)
               .Take(page).Select(sum => sum.AsDto()).ToList();

                totalRecords = _nativeOrganizationService.GetNativeOrganizationsSearch(filter.Search).Select(sum => sum.AsDto()).Count();

            }

            var pagedReponse = PaginationHelper.CreatePagedReponse<CargowiseNativeOrganizationDto>(pagedData, validFilter, totalRecords, _iUriService, route, filter.Search);
            return Ok(pagedReponse);
        }

        // GET: api/<UnlocoController>/Consignee
        [HttpGet]
        [Authorize]
        public IActionResult Get([FromQuery] PaginationFilterDto filter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);

            List<CargowiseNativeOrganizationSimplifiedDto> pagedData = _nativeOrganizationService.GetNativeOrganizationsSearch(filter).ToList();
            int totalRecords = (int)_nativeOrganizationService.GetNativeOrganizationsSearchCount(filter);

            var pagedReponse = PaginationHelper.CreatePagedReponse<CargowiseNativeOrganizationSimplifiedDto>(pagedData, validFilter, totalRecords, _iUriService, route, filter.Search);
            return Ok(pagedReponse);
        }

        // GET: api/<UnlocoController>/Consignee
        [HttpGet("consignee")]
        [Authorize]
        public IActionResult GetConsignee([FromQuery] PaginationFilterDto filter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);

            List<CargowiseNativeOrganizationSimplifiedDto> pagedData = _nativeOrganizationService.GetNativeOrganizationsSearch(filter, "consignee").ToList();
            int totalRecords = (int)_nativeOrganizationService.GetNativeOrganizationsSearchCount(filter, "consignee");

            var pagedReponse = PaginationHelper.CreatePagedReponse<CargowiseNativeOrganizationSimplifiedDto>(pagedData, validFilter, totalRecords, _iUriService, route, filter.Search);
            return Ok(pagedReponse);
        }

        [HttpGet("consignor")]
        [Authorize]
        public IActionResult GetConsignor([FromQuery] PaginationFilterDto filter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);

            List<CargowiseNativeOrganizationSimplifiedDto> pagedData = _nativeOrganizationService.GetNativeOrganizationsSearch(filter, "consignor").ToList();
            int totalRecords = (int)_nativeOrganizationService.GetNativeOrganizationsSearchCount(filter, "consignor");

            var pagedReponse = PaginationHelper.CreatePagedReponse<CargowiseNativeOrganizationSimplifiedDto>(pagedData, validFilter, totalRecords, _iUriService, route, filter.Search);
            return Ok(pagedReponse);
        }

        [HttpGet("forwarder")]
        [Authorize]
        public IActionResult GetForwarder([FromQuery] PaginationFilterDto filter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
            List<CargowiseNativeOrganizationSimplifiedDto> pagedData = _nativeOrganizationService.GetNativeOrganizationsSearch(filter, "forwarder").ToList();
            int totalRecords = (int)_nativeOrganizationService.GetNativeOrganizationsSearchCount(filter, "forwarder");
            var pagedReponse = PaginationHelper.CreatePagedReponse<CargowiseNativeOrganizationSimplifiedDto>(pagedData, validFilter, totalRecords, _iUriService, route, filter.Search);
            return Ok(pagedReponse);
        }

        // GET api/<OrganizationController>/5
        [HttpGet("{id}")]
        [Authorize]
        public IActionResult Get(int id)
        {
            try
            {
                return StatusCode(StatusCodes.Status501NotImplemented, "Not Implemented Yet");
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        // POST api/<OrganizationController>
        [HttpPost]
        [Authorize]
        public IActionResult Post([FromBody] string value)
        {
            try
            {
                return StatusCode(StatusCodes.Status501NotImplemented, "Not Implemented Yet");
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        // PUT api/<OrganizationController>/5
        [HttpPut("{id}")]
        [Authorize]
        public IActionResult Put(int id, [FromBody] string value)
        {
            try
            {
                return StatusCode(StatusCodes.Status501NotImplemented, "Not Implemented Yet");
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
        [HttpGet("ReadXML")]
        public IActionResult GetOrgXMLData()
        {
            var response = new AllResponseDto();
            try
            {
                object orgs = _nativeOrganizationService.GetOrganizationXMLData();
                response.Data = orgs;
                response.IsSuccess = true;
                response.Message = "Successfully Generate Container Data";
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

        }

        [HttpPost("GenerateOrgXML")]
        public IActionResult GenerateOrgXML(IFormFile file) 
        {
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    var org = _nativeOrganizationService.GenerateOrganizationData(stream);
                    return Ok(org);
                }
                
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        // DELETE api/<OrganizationController>/5
        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult Delete(int id)
        {
            try
            {
                return StatusCode(StatusCodes.Status501NotImplemented, "Not Implemented Yet");
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}
