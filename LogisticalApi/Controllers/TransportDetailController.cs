using LogisticalApi.Dtos;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransportDetailController : ControllerBase
    {
        private readonly ITransportDetailService _transportDetailService;
        private readonly ILogger<TransportDetailController> _logger;
        private AllResponseDto _response = new AllResponseDto();

        public TransportDetailController(
            ILogger<TransportDetailController> logger,
            ITransportDetailService transportDetailService)
        {
            _transportDetailService = transportDetailService;
            _logger = logger;
        }

        [HttpGet("{jobno}")]
        [Authorize]
        public IActionResult GetOne(string jobno)
        {
            try
            {
                var transportDetails = _transportDetailService.GetTransportDetails(jobno);
                _response.Data = transportDetails;
                _response.IsSuccess = true;
                _response.Message = "success fetching data";
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

    }
}

