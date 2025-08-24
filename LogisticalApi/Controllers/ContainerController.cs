using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using LogisticalApi.Dtos;
using LogisticalApi.Services;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Universal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContainerController : Controller
    {
        private readonly IContainerService _containerService;
        private readonly ILogger<ContainerController> _logger;
        private readonly IUriService _iUriService;
        private AllResponseDto _response = new AllResponseDto();
        public ContainerController(
            ILogger<ContainerController> logger,
            IContainerService containerService,
            IUriService uriService
            )
        {
            _containerService = containerService;
            _logger = logger;
            _iUriService = uriService;
        }

        [HttpGet("GetAllContainer")]
        [Authorize]
        public async Task<IActionResult> GetAllContainer()
        {
            try
            {
                var container = await _containerService.GetAllContainers();
                if (container == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Container is not available.";
                    return Ok(_response);
                }
                _response.Data = container;
                _response.IsSuccess = true;
                _response.Message = "Successfully retrieved containers data";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpPost("GetDataFromCW")]
        public IActionResult GetDataFromCW(IFormFile file)
        {
            var response = new AllResponseDto();
            try
            {
                object container = null;
                List<object> containerList = new List<object>();
                using (var stream = file.OpenReadStream())
                {
                    using (SpreadsheetDocument document = SpreadsheetDocument.Open(stream, false))
                    {

                        WorkbookPart workbookPart = document.WorkbookPart;
                        Sheet sheet = workbookPart.Workbook.Sheets.GetFirstChild<Sheet>();
                        WorksheetPart worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id);
                        SheetData sheetData = worksheetPart.Worksheet.Elements<SheetData>().First();

                        bool isHeader = true;

                        foreach (Row row in sheetData.Elements<Row>())
                        {
                            // Lewati header
                            if (isHeader)
                            {
                                isHeader = false;
                                continue;
                            }

                            var cells = row.Elements<Cell>().ToList();
                            container = new
                            {
                                ContainerNumber = GetCellValue(cells.ElementAtOrDefault(0), workbookPart),
                                Server = GetCellValue(cells.ElementAtOrDefault(1), workbookPart),
                                EnterpriseId = GetCellValue(cells.ElementAtOrDefault(2), workbookPart),
                                CompanyCode = GetCellValue(cells.ElementAtOrDefault(3), workbookPart),
                            };

                            containerList.Add(container);
                        }
                    }
                }
                container = _containerService.GetContainerFromCW(containerList);

                if (container == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Container number is not available.";
                    return Ok(response);
                }
                response.Data = container;
                response.IsSuccess = true;
                response.Message = "Successfully retrieved Container data";
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                response.Message = ex.Message;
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
