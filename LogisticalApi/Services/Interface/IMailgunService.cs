using Google.Apis.Calendar.v3.Data;
using LogisticalApi.Dtos.Email;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;
using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System;
using System.Threading.Tasks;

namespace LogisticalApi.Services.Interface
{
    public interface IMailgunService
    {
        
        void SendMailgun(SendMailgunDto Mailgun, string? Role = "");
        void SendMailInvitation(SendMailgunDto Mailgun);
        void SendBookingConfirmation(SendMailgunDto Mailgun, CurrentStaff Staff);
        void SendSubmittedShippingInstruction(SendMailgunDto Mailgun, CurrentStaff Staff);
        void SendShipInstructionAcknowledgment(SendMailgunDto Mailgun, bool isForVendor); 
    }
}
