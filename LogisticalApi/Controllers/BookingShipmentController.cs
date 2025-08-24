using CargowiseLibrary.UniversalShipment;
using ControlGlobalApi.Services.Interface;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Dtos.SummaryShipment;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;
using LogisticalApi.Services;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Universal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Text;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingShipmentController : ControllerBase
    {
        private readonly IUriService _iUriService;
        private readonly IBookingShipmentService _bookingShipmentService;
        private ILogger<BookingShipmentController> _logger;
        private readonly CurrentStaffHelper _currentStaff;
        private AllResponseDto _response = new AllResponseDto();
        public BookingShipmentController(
            IUriService iUriService,
            CurrentStaffHelper currentStaff,
            IBookingShipmentService bookingShipmentService,
            ILogger<BookingShipmentController> logger
            )
        {
            _iUriService = iUriService;
            _bookingShipmentService = bookingShipmentService;
            _currentStaff = currentStaff;
            _logger = logger;
        }

        //there is _universalShipmentRequestService just in case we need to request shipment

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetBookingShipments([FromQuery] PaginationFilterDto filter, [FromQuery] BookingFilterDto? bookingFilter)
        {
           
            try
            {
                var staff = _currentStaff.GetCurrentUser();

                var route = Request.Path.Value;
                var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
                int number = validFilter.PageNumber.GetValueOrDefault(1);
                int page = validFilter.PageSize.GetValueOrDefault(50);
                IEnumerable<LoglinesBooking> booking = await _bookingShipmentService.GetLoglinesBookings(staff,filter,bookingFilter);

                int indexStart = ((number - 1) * page) + 1;
                int indexEnd = indexStart + booking.Count() - 1;
                if (indexEnd == 0) indexStart = 0;
                int totalRecords = await _bookingShipmentService.GetTotalBookingNumber(staff,filter);
                var additionals = await _bookingShipmentService.GetStatusCounts(staff,null);
                var validStatuses = new HashSet<string> { "draft", "submitted", "others" };

                if (!string.IsNullOrEmpty(filter.Status) && validStatuses.Contains(filter.Status.ToLower()))
                {
                    var statusMap = new Dictionary<string, string>
                    {
                        { "draft", "DFT" },
                        { "submitted", "DSN" }
                    };

                    totalRecords = statusMap.TryGetValue(filter.Status.ToLower(), out var key)
                        ? additionals.GetValueOrDefault(key, 0)
                        : additionals.Where(kv => !statusMap.Values.Contains(kv.Key)).Sum(kv => kv.Value);
                    if (totalRecords < filter.PageSize) indexEnd = totalRecords;
                }
                var stats = new
                {
                    Draft = additionals.TryGetValue("DFT", out var draft) ? draft : 0,
                    Submitted = additionals.TryGetValue("DSN", out var submitted) ? submitted : 0,
                    Others = additionals
                            .Where(kv => kv.Key != "DFT" && kv.Key != "DSN")
                            .Sum(kv => kv.Value)

                };
                PagedResponseDto<List<LoglinesBooking>> pagedReponse = PaginationHelper.CreatePagedReponse<LoglinesBooking>(booking.ToList(), stats, validFilter, totalRecords, _iUriService, route, filter.Search, indexStart, indexEnd);

                return Ok(pagedReponse);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            };
        }

        [HttpPost("draft")]
        [Authorize]
        public async Task<IActionResult> DraftBookingShipmentAsync([FromBody] LoglinesBookingCreate form)
        {
            try
            {
                var user = _currentStaff.GetCurrentUser();
                CargowiseBookingShipment requestBooking = await _bookingShipmentService.DraftBookingShipment(form, user.Id);

                _response.Data = requestBooking;
                _response.IsSuccess = true;
                _response.Message = "success created draft!";

                _logger.LogInformation(_response.Message);

                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetCountStatus")]
        [Authorize]
        public async Task<IActionResult> GetStatusCount([FromQuery] DashboardFilterDto dashboardFilter)
        {
            try
            {
                var staff = _currentStaff.GetCurrentUser();
                var status = await _bookingShipmentService.GetStatusCounts(staff, dashboardFilter);
                _response.Data = status;
                _response.IsSuccess = true;
                _response.Message = "successfully get booking status count";
                return Ok(_response);
            }
            catch(Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetBookingMilestones")]
        [Authorize]
        public async Task<IActionResult> GetShipmentMilestone([FromQuery] DashboardFilterDto dashboardFilter)
        {
            try
            {
                var staff = _currentStaff.GetCurrentUser();
                var status = await _bookingShipmentService.GetStatusCounts(staff, dashboardFilter);

                var stats = new
                {
                    Draft = status.TryGetValue("DFT", out var draft) ? draft : 0, // code status draft still ("DFT") waiting for feature save as draft forwarding booking
                    DocumentSent = status.TryGetValue("DSN", out var documentSent) ? documentSent : 0,
                    Booked = status.TryGetValue("BKD", out var booked) ? booked : 0,
                    BookingConfirmed = status.TryGetValue("BKC", out var bookingConfirmed) ? bookingConfirmed : 0,

                };
                _response.Data = stats;
                _response.IsSuccess = true;
                _response.Message = "successfully get booking status count";
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetBookingMilestoneConcat")]
        [Authorize]
        public async Task<IActionResult> GetShipmentStatus(string bookingNo)
        {
            try
            {
                var currentStaff = _currentStaff.GetCurrentUser();
                var shipment = await _bookingShipmentService.GetBookingMilestone(currentStaff, bookingNo);
                if (shipment == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Booking number is not available.";
                    return Ok(_response);
                }
                _response.Data = shipment;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieved booking milestone data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("{bookNo}")]
        [Authorize]
        public IActionResult GetBookingShipment(string bookNo)
        {
            try
            {
                var shipment = _bookingShipmentService.GetLoglinesBooking(bookNo);
                if (shipment is not null)
                {
                    _response.Data = shipment;
                    _response.IsSuccess = true;
                    _response.Message = "successfully retrieved data";

                    _logger.LogInformation(_response.Message);
                    return Ok(_response);
                }
                return NotFound();
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }

        }

        [HttpPost("GetDataFromCW")]
        public IActionResult GetDataFromCW(IFormFile file)
        {
            var response = new AllResponseDto();
            try
            {
                object book = null;
                List<string> bookNo = new List<string>();
                using (var stream = file.OpenReadStream())
                {
                    using (SpreadsheetDocument document = SpreadsheetDocument.Open(stream, false))
                    {

                        WorkbookPart workbookPart = document.WorkbookPart;
                        Sheet sheet = workbookPart.Workbook.Sheets.GetFirstChild<Sheet>();
                        WorksheetPart worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id);
                        SheetData sheetData = worksheetPart.Worksheet.Elements<SheetData>().First();
                        foreach (Row row in sheetData.Elements<Row>())
                        {
                            foreach (Cell cell in row.Elements<Cell>())
                            {
                                bookNo.Add(GetCellValue(cell, workbookPart));
                            }
                        }
                    }
                }
                book = _bookingShipmentService.RequestBookingFromCW(bookNo,null);

                if (book == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Booking number is not available.";
                    return Ok(response);
                }
                response.Data = book;
                response.IsSuccess = true;
                response.Message = "Successfully retrieved Booking data";
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpGet("ReadXML")]
        public IActionResult GetBookingShipmentXMLData()
        {
            try
            {
                object bookings = _bookingShipmentService.GetBookingShipmentXMLData();
                _response.Data = bookings;
                _response.IsSuccess = true;
                _response.Message = "Successfully Generate Bookings Data";
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpPut("{bookingNo}")]
        [Authorize]
        public IActionResult UpdateBookingShipment([FromBody] UpdateBookingDto? updateBookingShipment)
        {
            try
            {
                _response.Message = "Can't Update Data";
                var user = _currentStaff.GetCurrentUser();
                var updatedBookingShipment = _bookingShipmentService.UpdateBookingShipment(updateBookingShipment, user);
                if (updatedBookingShipment is not null)
                {
                    _response.Data = updatedBookingShipment;
                    _response.IsSuccess = true;
                    _response.Message = "success upadated data";
                    return Ok(_response);
                }

                _logger.LogInformation(_response.Message);

                return UnprocessableEntity(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }
        [HttpPost("create")]
        [Authorize]
        public IActionResult createBooking([FromBody] LoglinesBookingCreate form)
        {
            try
            {
                var user = _currentStaff.GetCurrentUser();
                dynamic requestBooking = _bookingShipmentService.CreateBookingShipment(form, user.Id);

                if (requestBooking.Message is List<string> errors && errors.Any())
                {
                    var errorBuilder = new StringBuilder();
                    foreach (var error in errors)
                    {
                        errorBuilder.AppendLine(error);
                    }
                    throw new Exception(errorBuilder.ToString());
                }

                _response.Data = requestBooking;
                _response.IsSuccess = true;
                _response.Message = "success created data";

                _logger.LogInformation(_response.Message);

                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }

        }

        [HttpGet("list")]
        [Authorize]
        public IActionResult getFormOptions()
        {
            try
            {
                var getListBooking = _bookingShipmentService.getBookingFormOptions();
                _response.Data = getListBooking;
                _response.IsSuccess = true;
                _response.Message = "success fetching data";

                _logger.LogInformation(_response.Message);

                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetMetadata")]
        [Authorize]
        public IActionResult ReceiveDropdownData(string? mode,string? country, string? origin, string? destination, string? currency, string? company, string? container)
        {
            try
            {
                var metadata = _bookingShipmentService.GetCreateBookingMetadata(mode, country, origin, destination, currency, company, container);

                return Ok(metadata);
            }catch (Exception e) 
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
            
        }

        [HttpGet("GetContactMetadata")]
        [Authorize]
        public IActionResult ReceiveDropdownContactData(string? idCompany)
        {
            try
            {
                var metadata = _bookingShipmentService.GetContactOfCompany(idCompany);

                return Ok(metadata);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }

        }

        private string GetCellValue(Cell cell, WorkbookPart workbookPart)
        {
            string value = cell.CellValue?.InnerText;
            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                return workbookPart.SharedStringTablePart.SharedStringTable.ChildElements[Int32.Parse(value)].InnerText;
            }
            return value;
        }

    }
}
