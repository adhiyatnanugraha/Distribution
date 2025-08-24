using LogisticalApi.Dtos;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<StaffController> _logger;

        public OrderController(ILogger<StaffController> logger,
            IOrderService service
            )
        {
            _orderService = service;
        }

        [HttpGet("{jobno}")]
        [Authorize]

        public ActionResult<OrderDetailDto> GetOne(string jobno)
        {
            var response = new AllResponseDto();
            try
            {
                var transportDetails = _orderService.GetOneByShipmentId(jobno).Select(sum => sum.OrderDetailDto()).ToList();

                response.Data = transportDetails;
                response.IsSuccess = true;
                response.Message = "success fetching transport detail data";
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
