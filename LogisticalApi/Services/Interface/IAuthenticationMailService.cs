using System;
using LogisticalApi.Models;
using LogisticalApi.Dtos.Auth;


namespace LogisticalApi.Services.Interface
{
    public interface IAuthenticationMailService
    {
        AuthenticateResponseMail AuthenticateMail(AuthenticateMail model);
    }
}
