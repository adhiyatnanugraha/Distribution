using System;
using System.Collections.Generic;
using System.Linq;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Opportunity;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Filter;
using LogisticalApi.Helpers;
using LogisticalApi.Models.Opportunity;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.IOpportunity;
using LogisticalApi.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpportunityController : ControllerBase
    {
        private readonly IOpportunityService OpportunityService;
        private readonly IUriService iUriService;
        private AllResponseDto _response = new AllResponseDto();
        public OpportunityController(IOpportunityService OpportunityService, IUriService iUriService)
        {
            this.OpportunityService = OpportunityService;
            this.iUriService = iUriService;
        }

        [HttpGet]
        [Authorize]
        public ActionResult GetOpportunity([FromQuery] PaginationFilter filter)
        {
            var route = Request.Path.Value;
            var validFilter = new PaginationFilterDto(filter.PageNumber, filter.PageSize);
            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(50);

            PagedResponseDto<List<Opportunity>> pagedReponse = null;

            List<Opportunity> pagedData = null;
            int totalRecords = 0;

            IEnumerable<Opportunity> data = null;
            
            try
            {
                data = OpportunityService.GetOpportunity();
                pagedData = data.Skip((number - 1) * page).Take(page).ToList();
                totalRecords = data.Count();
                pagedReponse = PaginationHelper.CreatePagedReponse<Opportunity>(pagedData, validFilter, totalRecords, iUriService, route);
                return Ok(pagedReponse);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetOpportunityById(Guid id)
        {
            try
            {
            _response.Data = OpportunityService.GetOpportunityById(id);
            _response.IsSuccess = true;
            _response.Message = "successfully fetched data";

            return Ok(_response);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

            }
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateOpportunity([FromBody] CreateOpportunityDto Opportunity)
        {
            try
            {

                Opportunity item = new()
                {
                    Id = Guid.NewGuid(),
                    OpportunityId = Opportunity.OpportunityId,
                    InquiryId = Opportunity.InquiryId,
                    Description = Opportunity.Description,
                    ProductType = Opportunity.ProductType,
                    SalesType = Opportunity.SalesType,
                    LastQuotedDate = Opportunity.LastQuotedDate,
                    Status = Opportunity.Status,
                    Outcome = Opportunity.Outcome,
                    Stage = Opportunity.Stage,
                    EstimatedCloseDate = Opportunity.EstimatedCloseDate,
                    CloseDate = Opportunity.CloseDate,
                    NativeOrganizationId = Opportunity.NativeOrganizationId,
                    DetailsNote = Opportunity.DetailsNote,
                    PrimarySalesPerson = Opportunity.PrimarySalesPerson,
                    AssignedOffice = Opportunity.AssignedOffice,
                    EstimatedValue = Opportunity.EstimatedValue,
                    EstimatedValueCurrency = Opportunity.EstimatedValueCurrency,
                    CreatedAt = DateTime.Now,
                    CreatedBy = Opportunity.CreatedBy,
                };

                var createItem = OpportunityService.CreateOpportunity(item);
                if (createItem != null) 
                {
                    _response.Data = createItem;
                    _response.IsSuccess = true;
                    _response.Message = "success create Opportunity";
                } 
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "Failed to create Opportunity";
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
        public IActionResult UpdateOpportunity(Guid id, [FromBody] UpdateOpportunityDto OpportunityUpdate)
        {
            try
            {
                var existingItem = OpportunityService.GetOpportunityById(id);
                if (existingItem is null)
                {
                    return NotFound();
                }
                existingItem.OpportunityId = OpportunityUpdate.OpportunityId;
                existingItem.InquiryId = OpportunityUpdate.InquiryId;
                existingItem.Description = OpportunityUpdate.Description;
                existingItem.ProductType = OpportunityUpdate.ProductType;
                existingItem.SalesType = OpportunityUpdate.SalesType;
                existingItem.LastQuotedDate = OpportunityUpdate.LastQuotedDate;
                existingItem.Status = OpportunityUpdate.Status;
                existingItem.Outcome = OpportunityUpdate.Outcome;
                existingItem.Stage = OpportunityUpdate.Stage;
                existingItem.EstimatedCloseDate = OpportunityUpdate.EstimatedCloseDate;
                existingItem.CloseDate = OpportunityUpdate.CloseDate;
                existingItem.NativeOrganizationId = OpportunityUpdate.NativeOrganizationId;
                existingItem.DetailsNote = OpportunityUpdate.DetailsNote;
                existingItem.PrimarySalesPerson = OpportunityUpdate.PrimarySalesPerson;
                existingItem.AssignedOffice = OpportunityUpdate.AssignedOffice;
                existingItem.EstimatedValue = OpportunityUpdate.EstimatedValue;
                existingItem.EstimatedValueCurrency = OpportunityUpdate.EstimatedValueCurrency;
                existingItem.UpdatedAt = DateTime.Now;
                existingItem.UpdatedBy = OpportunityUpdate.UpdatedBy;

                var updateExistingItem = OpportunityService.UpdateOpportunity(existingItem);
                if (updateExistingItem is not null)
                {
                    _response.Data = updateExistingItem;
                    _response.IsSuccess = true;
                    _response.Message = "Successfully updated Data";
                    return Ok(_response);
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "Can't Update Data";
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
        public IActionResult DeleteOpportunity(Guid id)
        {
            try
            {

                bool isDeleted = false;
                isDeleted = OpportunityService.DeleteOpportunity(id);
                if (isDeleted == true)
                {
                    _response.Data = id;
                    _response.IsSuccess = true;
                    _response.Message = "data successfully deleted";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "data failed to deleted";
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
