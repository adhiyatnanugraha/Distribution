using LogisticalApi.Dtos;
using LogisticalApi.Dtos.LastMilestone;
using LogisticalApi.Helpers;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LastMilestoneController : ControllerBase
    {
        private readonly ILastMilestoneService _lastMilestoneService;

        public LastMilestoneController(
            ILastMilestoneService service
            )
        {
            _lastMilestoneService = service;

        }

        //there is _universalShipmentRequestService just in case we need to request shipment
        [HttpGet("{jobno}")]
        [Authorize]
        public ActionResult<MilestoneDto> GetOne(string jobno)
        {
            var transportDetails = _lastMilestoneService.GetMilestone(jobno).Select(sum => sum.MilestoneDto());
            var response = new AllResponseDto();
            response.Data = transportDetails;
            response.IsSuccess = true;
            response.Message = "success fetching data";
            return Ok(response);
        }
    }
}
