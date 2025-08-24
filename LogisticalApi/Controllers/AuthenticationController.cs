using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Auth;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly ILogger<AuthenticationController> _logger;
        private readonly IUserActivityService _userActivityService;


        public AuthenticationController(ILogger<AuthenticationController> logger, IAuthenticationService authenticationService, IUserActivityService userActivityService)
        {
            _authenticationService = authenticationService;
            _logger = logger;
            _userActivityService = userActivityService;
        }

        [HttpPost]
        public IActionResult Authenticate(AuthenticateRequestDto model)
        {
            try
            {
                var response = new AllResponseDto();
                var data = _authenticationService.Authenticate(model);
                if (data == null)
                {
                    response.Message = "Username or password is incorrect";
                    _logger.LogWarning(response.Message);
                    return BadRequest(response);
                }
                response.Data = data;
                response.IsSuccess = true;
                response.Message = "login successful";

                _userActivityService.CreateUserActivityForUser("User", "Login", "Login to the system", data.GetUser());

                _logger.LogInformation(response.Message);
                return Ok(response);
            }
            catch(InvalidOperationException e)
            {
                _logger.LogError(e, e.Message);
                var errorResponse = new AllResponseDto();
                errorResponse.Message = e.Message;
                errorResponse.IsSuccess = false;
                return BadRequest(errorResponse);

            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, e);
            }
        }

    }
}
