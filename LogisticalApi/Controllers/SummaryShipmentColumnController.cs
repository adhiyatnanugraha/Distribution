using LogisticalApi.Dtos;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SummaryShipmentColumnController : Controller
    {
        private readonly ISummaryShipmentColumnService _summaryShipmentColumnService;
        private readonly ILogger<SummaryShipmentColumnController> _logger;
        private AllResponseDto _response = new AllResponseDto();

        public SummaryShipmentColumnController(
            ILogger<SummaryShipmentColumnController> logger,
            ISummaryShipmentColumnService summaryShipmentColumnService)
        {
            _summaryShipmentColumnService = summaryShipmentColumnService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        public IActionResult Get()
        {
            try
            {
                CargowiseNativeStaff cUser = (CargowiseNativeStaff)HttpContext.Items["User"];

                var getUser = _summaryShipmentColumnService.GetColumn(cUser.Id.ToString());

                if (getUser is not null)
                {
                    _response.Data = getUser;
                    _response.IsSuccess = true;
                    _response.Message = "success fetching data";
                    return Ok(_response);
                }

                return UnprocessableEntity(_response);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
        [HttpPost]
        [Authorize]
        public IActionResult Post([FromBody] string[] getColumn)
        {
            try
            {
                CargowiseNativeStaff cUser = (CargowiseNativeStaff)HttpContext.Items["User"];

                var getUser = _summaryShipmentColumnService.GetColumn(cUser.Id.ToString());

                if (getUser is null)
                {
                    var newColumn = new SummaryShipmentColumn
                    {
                        Id = new Guid(),
                        User_id = cUser.Id.ToString(),
                        Column = getColumn,
                        CreatedAt = DateTime.Now,
                        CreatedBy = ""
                    };

                    var columns = _summaryShipmentColumnService.CreateColumn(newColumn);
                    if (columns is not null)
                    {
                        _response.Data = columns;
                        _response.IsSuccess = true;
                        _response.Message = "success created data";
                        return Ok(_response);
                    }
                }
                else
                {

                    getUser.Column = getColumn;

                    var columns = _summaryShipmentColumnService.UpdateColumn(getUser, cUser.Id.ToString());
                    if (columns is not null)
                    {
                        _response.Data = columns;
                        _response.IsSuccess = true;
                        _response.Message = "success updated data";
                        return Ok(_response);
                    }
                }

                return UnprocessableEntity(_response);
            }

            catch (Exception e)
            {
                //Logger.Error(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}
