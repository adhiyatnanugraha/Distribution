using System;
using System.Collections.Generic;
using System.Linq;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Communication;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Filter;
using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Services.Interface;
using LogisticalApi.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommunicationController : ControllerBase
    {
        private readonly ICommunicationService CommunicationService;
        private readonly IUriService iUriService;
        private readonly ILogger<CommunicationController> _logger;
        private AllResponseDto _response = new AllResponseDto();
        public CommunicationController(ICommunicationService CommunicationService, IUriService iUriService, ILogger<CommunicationController> logger)
        {
            this.CommunicationService = CommunicationService;
            this.iUriService = iUriService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        public ActionResult GetCommunication([FromQuery] PaginationFilter filter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(50);

            PagedResponseDto<List<Communication>> pagedReponse = null;

            List<Communication> pagedData = null;
            int totalRecords = 0;

            IEnumerable<Communication> data = null;

            try
            {
                data = CommunicationService.GetCommunication();
                pagedData = data.Skip((number - 1) * page).Take(page).ToList();
                totalRecords = data.Count();
                pagedReponse = PaginationHelper.CreatePagedReponse<Communication>(pagedData, validFilter, totalRecords, iUriService, route);
                _logger.LogInformation(pagedReponse.Message);
                return Ok(pagedReponse);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetCommunicationById(Guid id)
        {
            try
            {
                _response.Data = CommunicationService.GetCommunicationById(id);
                _response.IsSuccess = true;
                _response.Message = "successfully fetched data";
                _logger.LogInformation(_response.Message);
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateCommunication([FromBody] CreateCommunicationDto communication)
        {
            try
            {

                Communication item = new()
                {
                    Id = Guid.NewGuid(),
                    InquiryId = communication.InquiryId,
                    OpportunityId = communication.OpportunityId,
                    NativeOrganizationId = communication.NativeOrganizationId,
                    PrimaryContact = communication.PrimaryContact,
                    Method = communication.Method,
                    Subject = communication.Subject,
                    Purpose = communication.Purpose,
                    Status = communication.Status,
                    StaffCoordinator = communication.StaffCoordinator,
                    Location = communication.Location,
                    ScheduleDate = communication.ScheduleDate,
                    ActualDate = communication.ActualDate,
                    Duration = communication.Duration,
                    InternalNotes = communication.InternalNotes,
                    FollowUpNotes = communication.FollowUpNotes,
                    IsReminder = communication.IsReminder,
                    CreatedAt = DateTime.Now,
                    CreatedBy = communication.CreatedBy,
                };

                var createItem = CommunicationService.CreateCommunication(item);
                if (createItem != null)
                {
                    _response.Data = createItem;
                    _response.IsSuccess = true;
                    _response.Message = "success create Communication";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "Failed to create Communication";
                }
                _logger.LogInformation(_response.Message);
                return Ok(_response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public IActionResult UpdateCommunication(Guid id, [FromBody] UpdateCommunicationDto communicationUpdate)
        {
            try
            {
                var existingItem = CommunicationService.GetCommunicationById(id);
                if (existingItem is null)
                {
                    return NotFound();
                }
                existingItem.InquiryId = communicationUpdate.InquiryId;
                existingItem.OpportunityId = communicationUpdate.OpportunityId;
                existingItem.NativeOrganizationId = communicationUpdate.NativeOrganizationId;
                existingItem.PrimaryContact = communicationUpdate.PrimaryContact;
                existingItem.Method = communicationUpdate.Method;
                existingItem.Subject = communicationUpdate.Subject;
                existingItem.Purpose = communicationUpdate.Purpose;
                existingItem.Status = communicationUpdate.Status;
                existingItem.StaffCoordinator = communicationUpdate.StaffCoordinator;
                existingItem.Location = communicationUpdate.Location;
                existingItem.ScheduleDate = communicationUpdate.ScheduleDate;
                existingItem.ActualDate = communicationUpdate.ActualDate;
                existingItem.Duration = communicationUpdate.Duration;
                existingItem.InternalNotes = communicationUpdate.InternalNotes;
                existingItem.FollowUpNotes = communicationUpdate.FollowUpNotes;
                existingItem.IsReminder = communicationUpdate.IsReminder;
                existingItem.UpdatedAt = communicationUpdate.UpdatedAt;
                existingItem.UpdatedBy = communicationUpdate.UpdatedBy;

                var updateExistingItem = CommunicationService.UpdateCommunication(existingItem);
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
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult DeleteCommunication(Guid id)
        {
            try
            {

                bool isDeleted = false;
                isDeleted = CommunicationService.DeleteCommunication(id);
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
                _logger.LogError(e,e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}
