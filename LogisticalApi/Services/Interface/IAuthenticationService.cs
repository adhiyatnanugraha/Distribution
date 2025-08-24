using LogisticalApi.Dtos.Auth;

namespace LogisticalApi.Services.Interface
{
    public interface IAuthenticationService
    {
        AuthenticateResponseDto Authenticate(AuthenticateRequestDto model);
    }
}
