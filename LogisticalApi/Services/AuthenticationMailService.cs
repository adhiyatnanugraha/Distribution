using System;
using LogisticalApi.Services.Interface;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Models.Settings;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using LogisticalApi.Dtos.Auth;

namespace LogisticalApi.Services
{
    public class AuthenticationMailService : IAuthenticationMailService
    {
        private readonly IMDbNativeStaffRepository repository;
        private readonly IMDbNativeStaffRepository staffRepository;
        private readonly AppSettings appSettings;

        public AuthenticationMailService(IMDbNativeStaffRepository repository, IMDbNativeStaffRepository staffRepository, IOptions<AppSettings> appSettings)
        {
            this.repository = repository;
            this.staffRepository = staffRepository;
            this.appSettings = appSettings.Value;
        }

        public AuthenticateResponseMail AuthenticateMail(AuthenticateMail model)
        {
            var user = repository.GetNativeStaffByPortalEmail(model.Email.ToLower());

            if (user == null)
            {
                return null;
            }
            else
            {
                var userInfo = new AuthenticateResponseMail()
                {
                    Email = user.Email,
                    FullName = user?.FullName,
                    Token = user.ResetPassword.PasswordResetToken
                };

                return userInfo;
            }
        }
    }
}
