using LogisticalApi.Dtos;
using LogisticalApi.Helpers;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Universal;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UniversalTransactionController : ControllerBase
    {
        private readonly IUniversalTransactionService _transactionService;
        private readonly ILogger<UniversalTransactionController> _logger;
        private readonly IUriService _iUriService;
        private readonly CurrentStaffHelper _currentStaffHelper;
        private AllResponseDto _response = new AllResponseDto();

        public UniversalTransactionController(
            IUniversalTransactionService universalTransactionService,
            IUriService uriService,
            CurrentStaffHelper currentStaff
            )
        {
            _transactionService = universalTransactionService;
            _iUriService = uriService;
            _currentStaffHelper = currentStaff;
        }
        [HttpGet("ReadXML")]
        public IActionResult GetUniversalTransactionXMLData()
        {
            try
            {
                object transaction = _transactionService.GetUniversalTransactionXMLData();
                _response.Data = transaction;
                _response.IsSuccess = true;
                _response.Message = "Successfully Generate Invoice Data";
                return Ok(_response);

            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet("GetDataFromCW")]
        public IActionResult GetUniversalTransactionCWData()
        {
            try
            {
                    object transaction = _transactionService.RequestTransactionFromCW();
                _response.Data = transaction;
                _response.IsSuccess = true;
                _response.Message = "Successfully Generate Invoice Data";
                return Ok(_response);

            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _response.Message = e.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }
        
        [HttpPost("UploadXMl")]
        public IActionResult InsertDataFromCW(List<IFormFile> xmlFiles)
        {
            try
            {
                object transaction = _transactionService.InsertTransactionFromCW(xmlFiles);
                _response.Data = transaction;
                _response.IsSuccess = true;
                _response.Message = "Successfully Generate Invoice Data";
                return Ok(_response);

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
