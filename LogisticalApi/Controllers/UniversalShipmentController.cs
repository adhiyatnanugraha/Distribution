using CargowiseLibrary.UniversalShipment;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UniversalShipmentController : ControllerBase
    {
        private readonly IUniversalShipmentService _universalShipmentService;
        private readonly ILogger<UniversalShipmentController> _logger;
        private readonly IUriService _iUriService;
        private readonly CurrentStaffHelper _currentStaffHelper;
        private AllResponseDto _response = new AllResponseDto();
        private readonly IUserActivityService _userActivityService;
        public UniversalShipmentController(
            ILogger<UniversalShipmentController> logger,
            IUniversalShipmentService universalShipmentService,
            IUriService iUriService,
            IMinioService minioService,
            CurrentStaffHelper currentStaffHelper,
            IUserActivityService userActivityService)
        {
            _logger = logger;
            _universalShipmentService = universalShipmentService;
            _iUriService = iUriService;
            _userActivityService = userActivityService;
            _currentStaffHelper = currentStaffHelper;
        }

        // GET: api/<UniversalShipmentController>
        [HttpGet()]
        [Authorize]
        public async Task<IActionResult> Get([FromQuery] PaginationFilterDto filter, [FromQuery] DashboardFilterDto dashboardFilter,[FromQuery] ShipmentFilterDetailDto shipmentFilterDetail)
        {
            try
            {
                var currentStaff = _currentStaffHelper.GetCurrentUser();
                var route = Request.Path.Value;
                var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
                int number = validFilter.PageNumber.GetValueOrDefault(1);
                int page = validFilter.PageSize.GetValueOrDefault(50);
                IEnumerable<LoglinesShipment> shipments = await _universalShipmentService.GetUniversalShipments(currentStaff, filter,dashboardFilter ,shipmentFilterDetail);

                int indexStart = ((number - 1) * page) + 1;
                int indexEnd = indexStart + shipments.Count() - 1;
                if (indexEnd == 0) indexStart = 0;
                int totalRecords = 0;
                
                var additionals = await _universalShipmentService.GetStatusCounts(currentStaff, filter,null);
                // Convert all EventCode to Status
                var groupedStatusCounts = additionals
                    .GroupBy(keyValuePair => EventStatusLookup.GetStatus(keyValuePair.Key))
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(keyValuePair => keyValuePair.Value)
                    );

                if (!string.IsNullOrEmpty(filter.Status) && EventStatusLookup.AvailableEventStatusSet.Contains(filter.Status.ToLower()))
                {
                    totalRecords = groupedStatusCounts.GetValueOrDefault(filter.Status.ToLower(), 0);
                    if (totalRecords < filter.PageSize) indexEnd = totalRecords;
                } else
                {
                    totalRecords = additionals.Values.Sum();
                    if (totalRecords < filter.PageSize) indexEnd = totalRecords;
                }

                PagedResponseDto<List<LoglinesShipment>> pagedReponse = PaginationHelper.CreatePagedReponse<LoglinesShipment>(shipments.ToList(), groupedStatusCounts, validFilter, totalRecords, _iUriService, route, filter.Search, indexStart, indexEnd);

                return Ok(pagedReponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        // GET api/<UniversalShipmentController>/5
        [HttpGet("{shipmentNo}")]
        [Authorize]
        public IActionResult Get(string shipmentNo)
        {
            try
            {
                var shipment = _universalShipmentService.GetLogisticalShipment(shipmentNo);
                if (shipment == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Shipment number is not available.";
                    return Ok(_response);
                }
                _response.Data = shipment;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieved shipment data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }
        [HttpGet("ReadXML")]
        public IActionResult GetUniversalShipmentXMLData()
        {
            try
            {
                object shipments = _universalShipmentService.GetUniversalShipmentXMLData();
                _response.Data = shipments;
                _response.IsSuccess = true;
                _response.Message = "Successfully Generate Shipment Data";
                return Ok(_response);

            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpPost("GetDataFromCW")]
        public async Task<IActionResult> GetDataFromCW(IFormFile file)
        {
            try
            {
                object shipment;
                List<string> shipmentNo = new List<string>();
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
                                shipmentNo.Add(GetCellValue(cell, workbookPart));
                            }
                        }
                    }
                }
                shipment = _universalShipmentService.RequestShipmentsFromCW(shipmentNo);
                _response.Data = shipment;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieved shipment data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }


        [HttpGet("GetShipmentStatus")]
        [Authorize]
        public async Task<IActionResult> GetShipmentStatus([FromQuery] PaginationFilterDto filter, [FromQuery] DashboardFilterDto dashboardFilter)
        {
            try
            {
                var currentStaff = _currentStaffHelper.GetCurrentUser();
                var shipment = await _universalShipmentService.GetStatusCounts(currentStaff, filter,dashboardFilter);
                if (shipment == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Shipment number is not available.";
                    return Ok(_response);
                }
                _response.Data = shipment;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieved shipment status data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetShipmentMilestoneConcat")]
        [Authorize]
        public async Task<IActionResult> GetShipmentStatus(string shipmentNo)
        {
            try
            {
                var currentStaff = _currentStaffHelper.GetCurrentUser();
                var shipment = await _universalShipmentService.GetShipmentMilestone(currentStaff,shipmentNo);
                if (shipment == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Shipment is not available.";
                    return Ok(_response);
                }
                _response.Data = shipment;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieved shipment milestone data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetShipmentMilestones")]
        [Authorize]
        public async Task<IActionResult> GetShipmentMilestone([FromQuery] DashboardFilterDto dashboardFilter)
        {
            try
            {
                var staff = _currentStaffHelper.GetCurrentUser();
                var shipment = await _universalShipmentService.GetMilestoneStatusCounts(dashboardFilter, staff);
                if (shipment == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Shipment number is not available.";
                    return Ok(_response);
                }
                _response.Data = shipment;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieved shipment status data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetContainerTransportStatus")]
        [Authorize]
        public IActionResult GetContainerTransportStatus([FromQuery] DashboardFilterDto dashboardFilter)
        {
            try
            {
                var shipment = _universalShipmentService.GetContainerTransportCount(dashboardFilter);
                if (shipment == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Status is not available.";
                    return Ok(_response);
                }
                _response.Data = shipment;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieved status data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetInvoiceCountPerMonth")]
        [Authorize]
        public async Task<IActionResult> GetInvoiceCountPerMonth([FromQuery] DashboardFilterDto dashboardFilter, [FromQuery] String currencyCode)

        {
            try
            {
                var staff = _currentStaffHelper.GetCurrentUser();
                var shipment = await _universalShipmentService.GetShipmentInvoicePermonth(dashboardFilter, currencyCode, staff);
                if (shipment == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Invoice is not available.";
                    return Ok(_response);
                }
                _response.Data = shipment;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieved invoice data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetInvoicePaid")]
        [Authorize]
        public async Task<IActionResult> GetInvoicePaid([FromQuery] DashboardFilterDto dashboardFilter, [FromQuery] DateTime? overrideRefDate)
        {
            try
            {
                var staff = _currentStaffHelper.GetCurrentUser();
                var shipment = await _universalShipmentService.GetOpenInvoice(dashboardFilter, overrideRefDate, staff);
                if (shipment == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Invoice is not available.";
                    return Ok(_response);
                }
                _response.Data = shipment;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieved invoice data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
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

