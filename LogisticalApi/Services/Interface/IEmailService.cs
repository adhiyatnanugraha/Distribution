using LogisticalApi.Dtos.Email;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;

namespace LogisticalApi.Services.Interface
{
    public interface IEmailService
    {
        void SendEmail(MailMessage message);
        string CreateToken(EmailTokenDto tokenData);
        EmailTokenDto GetTokenData(string token);
        bool ValidateToken(string token);
        void MarkTokenAsUsed(string token);
    }
}
