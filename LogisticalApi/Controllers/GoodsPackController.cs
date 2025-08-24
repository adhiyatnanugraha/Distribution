using LogisticalApi.Dtos;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GoodsPackController : ControllerBase
    {
        private readonly IGoodsPackService _productLinesService;
        private readonly ILogger<GoodsPackController> _logger;

        public GoodsPackController(ILogger<GoodsPackController> logger, IGoodsPackService productLinesService)
        {
            _productLinesService = productLinesService;
            _logger = logger;
        }

        [HttpGet("{jobno}")]
        [Authorize]
        public IActionResult GetOne(string jobno)
        {
            var response = new AllResponseDto();
            try
            {
                var productLineData = _productLinesService.GetProductLinesByShipmentId(jobno);
                var productLineDtoed = productLineData.Select(sum => sum.ProductLinesDtos()).ToList();
                
                response.Data = productLineDtoed;
                response.IsSuccess = true;
                response.Message = "success fetching data";
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}
