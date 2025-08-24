using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly INativeCompanyService _nativeCompanyService;
        private readonly IUriService _iUriService;
        private readonly ILogger<CompanyController> _logger;

        public CompanyController(INativeCompanyService nativeCompanyService, ILogger<CompanyController> logger, IUriService iUriService)
        {
            _nativeCompanyService = nativeCompanyService;
            _iUriService = iUriService;
            _logger = logger;
        }
        // GET: api/<UnlocoController>
        [HttpGet]
        [Authorize]
        public IActionResult Get([FromQuery] PaginationFilterDto filter)
        {
            var route = Request.Path.Value;
            
            List<CargowiseNativeCompanySimplifiedDto> pagedData = _nativeCompanyService.GetSimplifiedNativeCompanyByFilter(filter);
            int totalRecords = (int) _nativeCompanyService.GetSimplifiedNativeCompanyByFilterCount(filter);

            var pagedReponse = PaginationHelper.CreatePagedReponse<CargowiseNativeCompanySimplifiedDto>(pagedData, filter, totalRecords, _iUriService, route, filter.Search);
            return Ok(pagedReponse);
        }

        [HttpPost("GenerateCompanyXML")]
        public IActionResult GenerateCompanyXML(IFormFile file)
        {
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    var org = _nativeCompanyService.GenerateCompanyData(stream);
                    return Ok($"Successfully saved {org.Count} company");
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }


        #region Unimplemented method
        // GET api/<CompanyController>/5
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

        // PUT api/<CompanyController>/5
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

        // DELETE api/<CompanyController>/5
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
        #endregion
    }
}
