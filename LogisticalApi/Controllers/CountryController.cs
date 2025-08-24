using LogisticalApi.Dtos;
using LogisticalApi.Helpers;
using LogisticalApi.Services.Interface.INative;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly INativeCountryService _nativeCountryService;
        private readonly ILogger<CountryController> _logger;

        public CountryController(ILogger<CountryController> logger, INativeCountryService nativeCountryService)
        {
            _nativeCountryService = nativeCountryService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        public IActionResult Get()
        {
            try
            {
                var nativeStaffs = _nativeCountryService.GetNativeCountries();
                var response = new AllResponseDto();

                response.Data = nativeStaffs;
                response.IsSuccess = true;
                response.Message = "success fetching state data";
                _logger.LogInformation(response.Message);
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }
    }
}
