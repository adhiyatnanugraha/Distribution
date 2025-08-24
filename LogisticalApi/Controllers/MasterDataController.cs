using System;
using LogisticalApi.Dtos;
using LogisticalApi.Helpers;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class MasterDataController : ControllerBase
  {
        private AllResponseDto _response = new AllResponseDto();
        private readonly IMasterDataService MasterDataService;
    public MasterDataController(IMasterDataService MasterDataService)
    {
        this.MasterDataService = MasterDataService;
    }

    [HttpGet]
    [Authorize]
    public ActionResult GetMasterData(string type)
    {
        try
        {
            _response.Data = MasterDataService.GetMasterData(type);
            _response.IsSuccess = true;
            _response.Message = "success fetching data ";

            return Ok(_response);
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);

        }
    }
  }
    
}
