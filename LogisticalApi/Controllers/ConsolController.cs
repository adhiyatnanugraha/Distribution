using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.ContainerData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Repositories.MongoDb;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Universal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsolController : Controller
    {
        private readonly IConsolService _consolService;
        private readonly ILogger<ConsolController> _logger;
        private readonly IUriService _iUriService;
        private AllResponseDto _response = new AllResponseDto();

        public ConsolController(ILogger<ConsolController> logger, IConsolService consolService, IUriService iUriService)
        {
            _consolService = consolService;
            _logger = logger;
            _iUriService = iUriService;
        }

        [HttpGet("Get")]
        [Authorize]
        public async Task<IActionResult> Get([FromQuery] PaginationFilterDto filter, [FromQuery] ContainerFilterDto container)
        {
            try
            {
                var route = Request.Path.Value;
                var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
                int number = validFilter.PageNumber.GetValueOrDefault(1);
                int page = validFilter.PageSize.GetValueOrDefault(50);
                IEnumerable<ConsolContainer> shipments = await _consolService.GetCcs(filter, container);

                int indexStart = ((number - 1) * page) + 1;
                int indexEnd = indexStart + shipments.Count() - 1;
                if (indexEnd == 0) indexStart = 0;
                int totalRecords = _consolService.GetCcTotal(filter, container);
                var a = new Dictionary<string, int> { };
                a = _consolService.GetCcStats(filter, container);
                var s = new List<string> { "All", "SEA", "AIR", "ROA" }
                    .ToDictionary(status => status, status => a.ContainsKey(status) ? a[status] : 0);
                s["OTHERS"] = a.Where(kv => !(new List<string> { "All", "SEA", "AIR", "ROA" }).Contains(kv.Key)).Sum(kv => kv.Value);
                PagedResponseDto<List<Object>> pagedReponse = PaginationHelper.CreatePagedReponse<Object>(shipments.ConsoleContainers().ToList(), s, validFilter, totalRecords, _iUriService, route, filter.Search, indexStart, indexEnd);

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

        [HttpGet]
        [Authorize]
        public IActionResult GetConsols([FromQuery] PaginationFilterDto paginationFilter, [FromQuery] ContainerFilterSummaryDto? summaryFilter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(paginationFilter.PageNumber, paginationFilter.PageSize);
            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(50);
            try
            {
                var data = _consolService.GetConsols(paginationFilter, summaryFilter);
                var statsIn = new[] {
                    new { Status = "SEA", Count = 0},
                    new { Status = "AIR", Count = 0 },
                    new { Status = "LAND", Count = 0 },
                    new { Status = "All", Count = 0}
                    };
                var statsAct = _consolService.GetStatusCounts(paginationFilter);
                var stats = statsAct.Concat(statsIn).DistinctBy(p => p.Status);
                int totalRecords = stats.Where(s => s.Status == "All").Sum(s => s.Count);
                int indexStart = ((number - 1) * page) + 1;
                int indexEnd = indexStart + data.Count() - 1;
                if (indexEnd == 0) indexStart = 0;
                PagedResponseDto<List<LoglinesContainer>> pagedReponse = PaginationHelper.CreatePagedReponse<LoglinesContainer>(data, new { Stats = stats }, validFilter, totalRecords, _iUriService, route, paginationFilter.Search, indexStart, indexEnd);
                return Ok(pagedReponse);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                var response = new AllResponseDto() { Message = e.Message };
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpGet("{containerNumber}")]
        [Authorize]
        public IActionResult GetContainerById(string containerNumber)
        {
            var response = new AllResponseDto();
            try
            {
                var containerData = _consolService.GetContainerByNumber(containerNumber);

                response.Data = containerData;
                response.IsSuccess = true;
                response.Message = "Succesfully Get Data";

                _logger.LogInformation(response.Message);
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

        [HttpPost("GetDataFromCW")]
        public IActionResult GetDataFromCW(IFormFile file)
        {
            var response = new AllResponseDto();
            try
            {
                object console = null;
                List<string> consolList = new List<string>();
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
                                consolList.Add(GetCellValue(cell, workbookPart));
                            }
                        }
                    }
                }
                console = _consolService.RequestConsolFromCW(consolList);

                if (console == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Console number is not available.";
                    return Ok(response);
                }
                response.Data = console;
                response.IsSuccess = true;
                response.Message = "Successfully retrieved Console data";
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
        public IActionResult GetConsolXMLData()
        {
            var response = new AllResponseDto();
            try
            {
                object consols = _consolService.GetConsolXMLData();
                response.Data = consols;
                response.IsSuccess = true;
                response.Message = "Successfully Generate Container Data";
                return Ok(response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, response);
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
