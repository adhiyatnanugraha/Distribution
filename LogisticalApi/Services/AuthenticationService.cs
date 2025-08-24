using LogisticalApi.Dtos.Auth;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LogisticalApi.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IMDbNativeStaffRepository _repository;
        private readonly IMDbNativeStaffRepository _staffRepo;
        private IConfiguration _config;

        public AuthenticationService(
            IMDbNativeStaffRepository repository,
            IMDbNativeStaffRepository staffRepo,
            IConfiguration config)
        {
            _repository = repository;
            _staffRepo = staffRepo;
            _config = config;
        }

        public AuthenticateResponseDto Authenticate(AuthenticateRequestDto model)
        {
            var user = _repository.GetStaffByEmail(model.Email.ToLower());

            // Return InvalidOperationException if email is not found
            if (user == null) throw new InvalidOperationException("Email not found or invalid, please enter a valid email address.");

            // return null if password is incorrect to create invalid credentials error message
            if (!BCrypt.Net.BCrypt.Verify(model.Password, user.Password)) return null;

            // return InvalidOperationException if user is not active
            if (user.IsActive == false) throw new InvalidOperationException("Your account has been suspended, please contact customer support for more information.");

            // update Last Login Time
            var updateLastLogin = _staffRepo.UpdateLastLogin(user.Id, DateTime.UtcNow);
            if (!updateLastLogin) return null;

            // Authentication successful, so generate JWT token
            var token = SaveSessions(user);
            return new AuthenticateResponseDto(user, token);
        }

        // helper methods
        private string SaveSessions(CargowiseNativeStaff user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.PrimarySid, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.FullName),
                new Claim(ClaimTypes.Role, user.UserRights.Role.RoleType.ToString())
            };

            var token = new JwtSecurityToken(_config["Jwt:Issuer"],
              _config["Jwt:Audience"],
              claims,
              expires: DateTime.Now.AddDays(1),
              signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
