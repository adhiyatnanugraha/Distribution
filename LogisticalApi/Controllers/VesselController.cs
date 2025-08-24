using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VesselController : ControllerBase
    {
        private readonly INativeVesselService _nativeVesselService;
        private readonly ILogger<VesselController> _logger;
        private readonly IUriService _iUriService;
        public VesselController(INativeVesselService nativeVesselService, IUriService iUriService)
        {
            _nativeVesselService = nativeVesselService;
            _iUriService = iUriService;

        }

        // GET: api/<VesselController>
        [HttpGet]
        public IActionResult Get([FromQuery] PaginationFilterDto filter)
        {

            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(50);

            List<CargowiseNativeVesselDto> pagedData;
            int totalRecords;

            if (string.IsNullOrEmpty(filter.Search))
            {
                pagedData = _nativeVesselService.GetNativeVessels().Skip((number - 1) * page)
               .Take(page).Select(sum => sum.AsDto()).ToList();

                totalRecords = _nativeVesselService.GetNativeVessels().Select(sum => sum.AsDto()).Count();

            }
            else
            {
                pagedData = _nativeVesselService.GetNativeVesselsSearch(filter.Search).Skip((number - 1) * page)
               .Take(page).Select(sum => sum.AsDto()).ToList();

                totalRecords = _nativeVesselService.GetNativeVesselsSearch(filter.Search).Select(sum => sum.AsDto()).Count();

            }

            var pagedReponse = PaginationHelper.CreatePagedReponse<CargowiseNativeVesselDto>(pagedData, validFilter, totalRecords, _iUriService, route, filter.Search);
            return Ok(pagedReponse);

        }


        // GET api/<VesselController>/5
        [HttpGet("{code}")]
        public IActionResult GetNativeVesselByCode(string code)
        {
            try
            {
                var response = new AllResponseDto();
                response.Data = _nativeVesselService.GetNativeVesselByCode(code);
                response.IsSuccess = true;
                response.Message = "success fetching vessel data";
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        // POST api/<VesselController>
        [HttpPost]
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

        // PUT api/<VesselController>/5
        [HttpPut("{id}")]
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

        // DELETE api/<VesselController>/5
        [HttpDelete("{id}")]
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
