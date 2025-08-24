using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Inquiry;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Filter;
using LogisticalApi.Helpers;
using LogisticalApi.Models.Inquiry;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InquiryController : ControllerBase
    {
        private readonly IInquiryService InquiryService;
        private readonly IUriService iUriService;
        private AllResponseDto _response = new AllResponseDto();
        public InquiryController(IInquiryService InquiryService, IUriService iUriService)
        {
            this.InquiryService = InquiryService;
            this.iUriService = iUriService;
        }

        [HttpGet]
        [Authorize]
        public ActionResult GetInquiry([FromQuery] PaginationFilter filter, DateTime? startDate = null, DateTime? endDate = null)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(50);

            PagedResponseDto<List<Inquiry>> pagedReponse = null;
            List<Inquiry> pagedData = null;
            int totalRecords = 0;
            IEnumerable<Inquiry> data = null;
            
            try
            {
                data = InquiryService.GetInquiry(startDate, endDate);
                pagedData = data.Skip((number - 1) * page).Take(page).ToList();
                totalRecords = data.Count();
                pagedReponse = PaginationHelper.CreatePagedReponse<Inquiry>(pagedData, validFilter, totalRecords, iUriService, route);
                return Ok(pagedReponse);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetInquiryById(Guid id)
        {
            try
            {
            _response.Data = InquiryService.GetInquiryById(id);
            _response.IsSuccess = true;
            _response.Message = "success fetching data ";

            return Ok(_response);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateInquiry([FromBody] CreateInquiryDto inquiry)
        {
            try
            {

                Inquiry item = new()
                {
                    Id = Guid.NewGuid(),
                    NativeStaffId = inquiry.NativeStaffId,
                    Type = inquiry.Type,
                    SalesRep = inquiry.SalesRep,
                    Status = inquiry.Status,
                    Package = new () 
                    {
                        Quantity = inquiry.Package.Quantity,
                        Length = inquiry.Package.Length,
                        Height = inquiry.Package.Height,
                        Volume = inquiry.Package.Volume,
                    },
                    originAddress = inquiry.originAddress,
                    destinationAddress = inquiry.destinationAddress,
                    isConvertedOpportunity = inquiry.isConvertedOpportunity,
                    CreatedAt = DateTime.Now,
                    CreatedBy = inquiry.CreatedBy,
                };

                var createItem = InquiryService.CreateInquiry(item);
                if (createItem != null) 
                {
                    _response.Data = createItem;
                    _response.IsSuccess = true;
                    _response.Message = "success create inquiry";
                } 
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "Failed to create inquiry";
                }
                
                return Ok(_response);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public IActionResult UpdateInquiry(Guid id, [FromBody] UpdateInquiryDto inquiryUpdate)
        {
            try
            {
                _response.IsSuccess = false;
                _response.Message = "Can't Update Data";
                var existingItem = InquiryService.GetInquiryById(id);
                if (existingItem is null)
                {
                    return NotFound();
                }
                existingItem.NativeStaffId = inquiryUpdate.NativeStaffId;
                existingItem.Type = inquiryUpdate.Type;
                existingItem.SalesRep = inquiryUpdate.SalesRep;
                existingItem.Status = inquiryUpdate.Status;
                existingItem.Package.Quantity = inquiryUpdate.Package.Quantity;
                existingItem.Package.Length = inquiryUpdate.Package.Length;
                existingItem.Package.Height = inquiryUpdate.Package.Height;
                existingItem.Package.Volume = inquiryUpdate.Package.Volume;
                existingItem.originAddress = inquiryUpdate.originAddress;
                existingItem.destinationAddress = inquiryUpdate.destinationAddress;
                existingItem.isConvertedOpportunity = inquiryUpdate.isConvertedOpportunity;
                existingItem.UpdatedAt = DateTime.Now;
                existingItem.UpdatedBy = inquiryUpdate.UpdatedBy;

                var updateExistingItem = InquiryService.UpdateInquiry(existingItem);
                if (updateExistingItem is not null)
                {
                    _response.Data = updateExistingItem;
                    _response.IsSuccess = true;
                    _response.Message = "Successfully updated Data";
                    return Ok(_response);
                }
                return UnprocessableEntity(_response);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult DeleteInquiry(Guid id)
        {
            try
            {
                _response.IsSuccess = false;
                _response.Message = "data failed to deleted";
                bool isDeleted = false;
                isDeleted = InquiryService.DeleteInquiry(id);
                if (isDeleted == true)
                {
                    _response.Data = id;
                    _response.IsSuccess = true;
                    _response.Message = "successfully deleted data";
                }
                return Ok(_response);

            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}
