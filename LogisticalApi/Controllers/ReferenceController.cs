using LogisticalApi.Dtos;
using LogisticalApi.Dtos.OrderDto;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReferenceController : ControllerBase
    {
        private readonly IReferenceService referenceService;
        private AllResponseDto _response = new AllResponseDto();

        public ReferenceController(
            IReferenceService service
            )
        {
            this.referenceService = service;
            
        }


        [HttpGet("{jobno}")]
        [Authorize]

        public ActionResult<ReferenceDetailDto> GetOne(string jobno)
        {
            var transportDetails = referenceService.GetOneByShipmentId(jobno).Select(sum => sum.ReferenceDetailDto()).ToList();
            _response.Data = transportDetails;
            _response.IsSuccess = true;
            _response.Message = "success fetching shipment data";
            return Ok(_response);
        }


    }
}
