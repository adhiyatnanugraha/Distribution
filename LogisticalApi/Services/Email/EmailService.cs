using LogisticalApi.Dtos.Email;
using LogisticalApi.Services.Interface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace LogisticalApi.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private static readonly Dictionary<string, EmailTokenDto> _tokens = new Dictionary<string, EmailTokenDto>();
        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }

        public void SendEmail (MailMessage message)
        {
            NetworkCredential credential = new NetworkCredential("birusenja083@gmail.com", "1ndonesiA!");
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = credential,
                EnableSsl = true
            };

            try
            {
                client.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in CreateMessageWithAttachment(): {0}",
                    ex.ToString());
            }
        }
        public string CreateToken(EmailTokenDto tokenData)
        {
            var token = CreateRandomToken();
            tokenData.Token = token;
            tokenData.CreatedAt = DateTime.UtcNow;
            tokenData.ExpiresAt = DateTime.UtcNow.AddDays(7); // Token berlaku 7 hari
            tokenData.IsUsed = false;

            _tokens[token] = tokenData;
            return token;
        }
        public EmailTokenDto GetTokenData(string token)
        {
            if (_tokens.TryGetValue(token, out var tokenData))
            {
                return tokenData;
            }
            return null;
        }

        public bool ValidateToken(string token)
        {
            if (_tokens.TryGetValue(token, out var tokenData))
            {
                return !tokenData.IsUsed && DateTime.UtcNow < tokenData.ExpiresAt;
            }
            return false;
        }

        public void MarkTokenAsUsed(string token)
        {
            if (_tokens.TryGetValue(token, out var tokenData))
            {
                tokenData.IsUsed = true;
            }
        }
        private string CreateRandomToken()
        {
            return Convert.ToHexString(RandomNumberGenerator.GetBytes(64));
        }
    }
}
