using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Services;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.IUniversal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UniversalDocumentController : ControllerBase
    {
        private readonly IUniversalDocumentRequestService _universalDocumentRequestService;
        private readonly IDocumentService _documentService;
        private AllResponseDto _response = new AllResponseDto();

        public UniversalDocumentController(IUniversalDocumentRequestService universalDocumentRequestService, IDocumentService documentService)
        {
            _universalDocumentRequestService = universalDocumentRequestService;
            _documentService = documentService;
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateDocument([FromForm] CargowiseUniversalDocumentCreate postCreate)
        {
            try
            {
                CargowiseSimpleUniversalDocumentRequest doc;

                // If draft
                if (postCreate.JobKey.Substring(0, 2).ToUpper() == "D-")
                {
                    doc = _universalDocumentRequestService.UploadUniversalDocumentToDatabase(postCreate);
                }
                else
                {
                    doc = _universalDocumentRequestService.UploadUniversalDocumentToWiseCloudAndDatabase(postCreate);
                }

                return StatusCode(StatusCodes.Status201Created, doc);
            }
            catch (InvalidOperationException e)
            {
                return BadRequest(e.Message);
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("{jobKey}")]
        [Authorize]
        public IActionResult GetDocuments([FromQuery]PaginationFilterDto filter, string jobKey)
        {
            try
            {
                var docs = _universalDocumentRequestService.GetUniversalDocumentRequestByJobKey(jobKey);
                return StatusCode(StatusCodes.Status200OK, docs);

            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("{jobKey}/{fileName}")]
        [Authorize]
        public IActionResult GetDocuments(string jobKey, string fileName)
        {
            try
            {
                var result = _universalDocumentRequestService.GetUniversalDocumentRequestByDocumentName(jobKey, fileName);

                if (result == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, null);
                }

                return result;
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}
