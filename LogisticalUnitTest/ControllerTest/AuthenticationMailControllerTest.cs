using LogisticalApi.Controllers;
using LogisticalApi.Dtos.Auth;
using Microsoft.Extensions.Logging;
using FakeItEasy;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using FluentAssertions;
using LogisticalApi.Services.Interface.INative;

namespace LogisticalUnitTest.ControllerTest
{
    public class AuthenticationMailControllerTest
    {
        private readonly IAuthenticationMailService _authenticationMailService;
        private readonly IMailgunService _mailgunService;
        private readonly INativeStaffService _staffService;
        private readonly ILogger<AuthenticationMailController> _logger;

        public AuthenticationMailControllerTest()
        {
            _authenticationMailService = A.Fake<IAuthenticationMailService>();
            _mailgunService = A.Fake<IMailgunService>();
            _staffService = A.Fake<INativeStaffService>();
            _logger = A.Fake<ILogger<AuthenticationMailController>>();
    }

        [Test]

        public void AuthentucateMail_ReturnOK()
        {
            // Arrange
            var authMailController = new AuthenticationMailController(_authenticationMailService,_mailgunService,_staffService,_logger);
            var testModel = A.Fake<AuthenticateMail>();
            var responsData = A.Fake<AuthenticateResponseMail>();
            A.CallTo(() => _authenticationMailService.AuthenticateMail(testModel)).Returns(responsData);

            // Act
            var result = authMailController.AuthenticateMail(testModel);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType(typeof(OkObjectResult));
        }
    }
}
