using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Contact;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Filter;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IContactService ContactService;
        private readonly IUriService iUriService;
        private readonly ILogger<ContactController> _logger;
        private AllResponseDto _response = new AllResponseDto();
        public ContactController(IContactService ContactService, IUriService iUriService, ILogger<ContactController> logger)
        {
            this.ContactService = ContactService;
            this.iUriService = iUriService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        public ActionResult GetContact([FromQuery] PaginationFilter filter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(50);

            PagedResponseDto<List<Contact>> pagedReponse = null;

            List<Contact> pagedData = null;
            int totalRecords = 0;

            IEnumerable<Contact> data = null;

            try
            {
                data = ContactService.GetContact();
                pagedData = data.Skip((number - 1) * page).Take(page).ToList();
                totalRecords = data.Count();
                pagedReponse = PaginationHelper.CreatePagedReponse<Contact>(pagedData, validFilter, totalRecords, iUriService, route);
                _logger.LogInformation(pagedReponse.Message);
                return Ok(pagedReponse);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetContactById(Guid id)
        {
            try
            {
                _response.Data = ContactService.GetContactById(id);
                _response.IsSuccess = true;
                _response.Message = "successfully fetched data";

                _logger.LogInformation(_response.Message);
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateOpportunity([FromBody] CreateContactDto Contact)
        {
            try
            {

                Contact item = new()
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = Contact.OrganizationId,
                    JobTitle = Contact.JobTitle,
                    Name = Contact.Name,
                    Email = Contact.Email,
                    Phone = Contact.Phone,
                    CreatedAt = DateTime.Now,
                    CreatedBy = Contact.CreatedBy,
                };

                var createItem = ContactService.CreateContact(item);
                if (createItem != null)
                {
                    _response.Data = createItem;
                    _response.IsSuccess = true;
                    _response.Message = "success create Contact";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "Failed to create Contact";
                }

                _logger.LogInformation(_response.Message);
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public IActionResult UpdateContact(Guid id, [FromBody] UpdateContactDto ContactUpdate)
        {
            try
            {
                var existingItem = ContactService.GetContactById(id);
                if (existingItem is null)
                {
                    return NotFound();
                }
                existingItem.OrganizationId = ContactUpdate.OrganizationId;
                existingItem.JobTitle = ContactUpdate.JobTitle;
                existingItem.Name = ContactUpdate.Name;
                existingItem.Email = ContactUpdate.Email;
                existingItem.Phone = ContactUpdate.Phone;
                existingItem.UpdatedAt = DateTime.Now;
                existingItem.UpdatedBy = ContactUpdate.UpdatedBy;

                var updateExistingItem = ContactService.UpdateContact(existingItem);
                if (updateExistingItem is not null)
                {
                    _response.Data = updateExistingItem;
                    _response.IsSuccess = true;
                    _response.Message = "Successfully updated Data";
                    return Ok(_response);
                }
                _logger.LogInformation(_response.Message);
                return UnprocessableEntity(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult DeleteContact(Guid id)
        {
            try
            {

                bool isDeleted = false;
                isDeleted = ContactService.DeleteContact(id);
                if (isDeleted == true)
                {
                    _response.Data = id;
                    _response.IsSuccess = true;
                    _response.Message = "data successfully deleted";
                }

                _logger.LogInformation(_response.Message);
                return Ok(_response);

            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}
