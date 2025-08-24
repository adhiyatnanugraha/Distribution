using LogisticalApi.Controllers;
using LogisticalApi.Dtos.Auth;
using Microsoft.Extensions.Logging;
using FakeItEasy;
using LogisticalApi.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using FluentAssertions;

namespace LogisticalUnitTest
{
    public class AuthenticationControllerTest
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly ILogger<AuthenticationController> _logger;

        public AuthenticationControllerTest()
        {
            _logger = A.Fake<ILogger<AuthenticationController>>();
            _authenticationService = A.Fake<IAuthenticationService>();
        }

        /*[Test]
        public void Authenticate_ReturnOk()
        {
            // Arrange
            var authController = new AuthenticationController(_logger, _authenticationService);
            var testAuthenticate = A.Fake<AuthenticateRequestDto>(); 
            var loginData = A.Fake<AuthenticateResponseDto>();
            A.CallTo(() => _authenticationService.Authenticate(testAuthenticate)).Returns(loginData);
            
            // Act
            var result = authController.Authenticate(testAuthenticate);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType(typeof(OkObjectResult));
        }*/
    }
}
