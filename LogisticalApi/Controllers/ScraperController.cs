using ControlGlobalApi.Services;
using LogisticalApi.Dtos;
using LogisticalApi.Models;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    public class ScrapperController : ControllerBase
    {
        private readonly IWebScrapingService _statusService;
        private readonly ILogger<ScrapperController> _logger;
        private AllResponseDto _response = new AllResponseDto();

        public ScrapperController(
            ILogger<ScrapperController> logger,
            IWebScrapingService statusService)
        {
            _logger = logger;
            _statusService = statusService;
        }

        [HttpGet("ifb")]
        [Authorize]
        public async Task<IActionResult> GetIFB()
        {
            try
            {
               //Used when saving IFB News to MongoDB
                //_statusService.WebScrapeIFBAsync();
                //_response.IsSuccess = true;
                //_response.Message = "success fetching status data";
                //return Ok(_response);
                var IFBNews =  await _statusService.WebScrapeIFBAsync();
                _response.Data = IFBNews;
                _response.IsSuccess = true;
                _response.Message = "success fetching status data";
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }


        [HttpGet("sse")]
        public async Task<IActionResult> GetSSE()
        {
            try
            {
               var SSEIndex = await _statusService.WebScrapeSSEAsync();
                _response.Data = SSEIndex;
                _response.IsSuccess = true;
                _response.Message = "success fetching status data";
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
