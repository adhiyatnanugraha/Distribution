using Microsoft.AspNetCore.Mvc;
using Amazon.Runtime.Internal.Util;
using LogisticalApi.Dtos;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.Staff;
using LogisticalApi.Services;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NLog;
using System;
using LogisticalApi.Models.CargowiseData;
using Microsoft.AspNetCore.Authorization;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SummaryBookingColumnController : Controller
    {
        private readonly ISummaryBookingColumnService _summaryBookingColumnService;
        private readonly ILogger<SummaryBookingColumnController> _logger;
        private AllResponseDto _response = new AllResponseDto();

        public SummaryBookingColumnController(
            ILogger<SummaryBookingColumnController> logger,
            ISummaryBookingColumnService summaryBookingColumnService)
        {
            _summaryBookingColumnService = summaryBookingColumnService;
            _logger = logger;
        }

        [HttpGet("booking")]
        [Authorize]
        public IActionResult Gets()
        {
            try
            {
                //var mode = bookingData.Mode;
                var getBooking = _summaryBookingColumnService.GetData();
                _response.Data = getBooking;
                _response.IsSuccess = true;
                _response.Message = "success fetching booking data";
                return Ok(_response);

            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
        [HttpGet]
        [Authorize]
        public IActionResult Get()
        {
            try
            {
                CargowiseNativeStaff cUser = (CargowiseNativeStaff)HttpContext.Items["User"];

                var getUser = _summaryBookingColumnService.GetColumn(cUser.Id.ToString());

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

        [HttpPost("booking")]
        [Authorize]
        public IActionResult Posts([FromBody] BookingData bookingData)
        {
            try
            {
                CargowiseNativeStaff cUser = (CargowiseNativeStaff)HttpContext.Items["User"];

                var newBooking = new BookingData
                {
                    Id = new Guid(),
                    Mode = bookingData.Mode,
                    ShipperCODAmount = bookingData.ShipperCODAmount,
                    ContainerTable_Type = bookingData.ContainerTable_Type,
                    PacksTable_PackType = bookingData.PacksTable_PackType,
                };
                var columns = _summaryBookingColumnService.CreateData(bookingData, cUser.Id.ToString());
                _response.Data = columns;
                _response.IsSuccess = true;
                _response.Message = "success created data";
                return Ok(_response);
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

                var getUser = _summaryBookingColumnService.GetColumn(cUser.Id.ToString());

                if (getUser is null)
                {
                    var newColumn = new SummaryBookingColumn
                    {
                        Id = new Guid(),
                        User_id = cUser.Id.ToString(),
                        Column = getColumn,
                        CreatedAt = DateTime.Now,
                        CreatedBy = ""
                    };

                    var columns = _summaryBookingColumnService.CreateColumn(newColumn);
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

                    var columns = _summaryBookingColumnService.UpdateColumn(getUser, cUser.Id.ToString());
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
