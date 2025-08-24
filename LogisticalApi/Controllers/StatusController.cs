using LogisticalApi.Dtos;
using LogisticalApi.Models;
using LogisticalApi.Services.Interface.INative;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    public class StatusController : ControllerBase
    {
        private readonly IStatusService _statusService;
        private readonly ILogger<StatusController> _logger;
        private AllResponseDto _response = new AllResponseDto();

        public StatusController(ILogger<StatusController> logger, IStatusService statusService)
        {
            _logger = logger;
            _statusService = statusService;
        }

        [HttpGet]
        [Authorize]

        public IActionResult GetStatuses()
        {
            try
            {
                IEnumerable<StatusData> statuses = _statusService.GetNativeStaffs();
                _response.Data = statuses;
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

        [HttpGet("{id}")]
        [Authorize]

        public IActionResult Get(Guid id)
        {
            try
            {
                var status = _statusService.GetStatus(id);
                _response.Data = status?.AsDto();
                _response.IsSuccess = true;
                _response.Message = "success fetching status data by id";
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateStatus([FromBody] StatusData StatusData)
        {
            try
            {
                _response.Message = "Can't Update Data";
                var newStatus = new StatusData
                {
                    Id = new Guid(),
                    HEXCODE = StatusData.HEXCODE,
                    NAME = StatusData.NAME,
                };

                var createdStatus = _statusService.CreateStatus(newStatus);
                if (createdStatus is not null)
                {
                    _response.Data = StatusData.CreateAsDto();
                    _response.IsSuccess = true;
                    _response.Message = "succes create data";
                    return Ok(_response);
                }

                return UnprocessableEntity(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpPut("{id}")]
        [Authorize]

        public IActionResult UpdateNativeStaff(Guid id, [FromBody] StatusData statusData)
        {
            try
            {
                _response.Message = "Can't Update Data";
                var getStatus = _statusService.GetStatus(id);
                if (getStatus is null)
                {
                    return NotFound("Status Not Found");
                }
                else
                {
                    getStatus.HEXCODE = statusData.HEXCODE;
                    getStatus.NAME = statusData.NAME;

                    var updatedStatus = _statusService.UpdateStatus(getStatus);
                    if (updatedStatus is not null)
                    {
                        _response.Data = updatedStatus.AsDto();
                        _response.IsSuccess = true;
                        _response.Message = "success update data";
                        return Ok(_response);
                    }
                }
                return UnprocessableEntity(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]

        public IActionResult DeleteStatus(Guid id)
        {
            try
            {
                _response.Message = "Can't Update Data";
                var DeleteStatus = _statusService.DeleteStatus(id);
                if (DeleteStatus is not true)
                {
                    return NotFound("Delete IsSuccess Failed");
                }
                else
                {
                    _response.IsSuccess = true;
                    _response.Message = "success delete data";
                    return Ok(_response);
                }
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
