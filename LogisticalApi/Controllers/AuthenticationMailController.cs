using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Auth;
using LogisticalApi.Dtos.Email;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using Microsoft.AspNetCore.Mvc;


[Route("api/[controller]")]
[ApiController]
public class AuthenticationMailController : ControllerBase
{
    private readonly IAuthenticationMailService authenticationMailService;
    private readonly IMailgunService MailgunService;
    private readonly INativeStaffService StaffService;
    private readonly ILogger<AuthenticationMailController> _logger;

    public AuthenticationMailController(IAuthenticationMailService authenticationMailService, IMailgunService mailgunService, INativeStaffService staffService, ILogger<AuthenticationMailController> logger)
    {
        this.authenticationMailService = authenticationMailService;
        MailgunService = mailgunService;
        StaffService = staffService;
        _logger = logger;
    }
    [HttpPost("forgotPassword")]
    public IActionResult AuthenticateMail(AuthenticateMail model)
    {
        try
        {
            var auth = authenticationMailService.AuthenticateMail(model);
            var response = new AllResponseDto();

            if (auth == null)
            {
                response.IsSuccess = false;
                response.Message = "Sending Failed";
                _logger.LogInformation(response.Message);
                return Ok(response);
            }
            else
            {
                string MailType = "forgotPassword";
                SendMailgunDto Mailgun = new SendMailgunDto()
                {
                    Email = auth.Email,
                    UserName = auth.UserName,
                    FullName = auth.FullName,
                    MailType = MailType
                };
                MailgunService.SendMailgun(Mailgun);
                response.IsSuccess = true;
                response.Message = "Sending Success";
                _logger.LogInformation(response.Message);
                return Ok(response);
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }
}
