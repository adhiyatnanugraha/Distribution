using LogisticalApi.Dtos.CargowiseData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnlocoController : ControllerBase
    {
        private readonly INativeUnlocoService _nativeUnlocoService;
        private readonly ILogger<UnlocoController> _logger;
        private readonly IUriService _iUriService;

        public UnlocoController(INativeUnlocoService nativeUnlocoService, IUriService iUriService, ILogger<UnlocoController> logger)
        {
            _nativeUnlocoService = nativeUnlocoService;
            _iUriService = iUriService;
            _logger = logger;
        }

        // GET: api/<UnlocoController>
        [HttpGet]
        [Authorize]

        public ActionResult<CargowiseNativeUnlocoDto> Get([FromQuery] PaginationFilterDto filter)
        {
            try
            {
                var route = Request.Path.Value;
                var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
                int number = validFilter.PageNumber.GetValueOrDefault(1);
                int page = validFilter.PageSize.GetValueOrDefault(50);

                List<CargowiseNativeUnlocoDto> pagedData;
                int totalRecords;

                if (string.IsNullOrEmpty(filter.Search))
                {
                    pagedData = _nativeUnlocoService.GetNativeUnlocos().Skip((number - 1) * page)
                   .Take(page).Select(sum => sum.AsDto()).ToList();

                    totalRecords = _nativeUnlocoService.GetNativeUnlocos().Select(sum => sum.AsDto()).Count();

                }
                else
                {
                    pagedData = _nativeUnlocoService.GetNativeUnlocosSearch(filter.Search).Skip((number - 1) * page)
                   .Take(page).Select(sum => sum.AsDto()).ToList();

                    totalRecords = _nativeUnlocoService.GetNativeUnlocosSearch(filter.Search).Select(sum => sum.AsDto()).Count();

                }

                var pagedReponse = PaginationHelper.CreatePagedReponse<CargowiseNativeUnlocoDto>(pagedData, validFilter, totalRecords, _iUriService, route, filter.Search);
                return Ok(pagedReponse);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }

        }

        // GET api/<UnlocoController>/5
        [HttpGet("{id}")]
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

        // POST api/<UnlocoController>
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

        // PUT api/<UnlocoController>/5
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

        // DELETE api/<UnlocoController>/5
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
