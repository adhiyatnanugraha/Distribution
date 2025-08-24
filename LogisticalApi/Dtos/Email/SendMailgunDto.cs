using System;
using System.Collections.Generic;
using MimeKit;

namespace LogisticalApi.Dtos.Email
{
    public class SendMailgunDto
    {
        public string Email { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string MailType { get; set; }
        public Nullable<DateTime> Date {get; set;}
        public string AttachmentPath {get; set;}
        public string Token {  get; set;}
        public string? BookingReference { get; set; }
        public string? OriginPort { get; set; }
        public string? DestinationPort { get; set; }
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? Consignee { get; set; }
        public string? Consignor { get; set; }
        public string? NotifyParty { get; set; }
        public string? EstimatedDelivery { get; set; }
        public string? ContainerInfo { get; set; }
        public string? VendorEmail { get; set; }
        public string? VendorName { get; set; }
        public string? OperatorEmail { get; set; }

        public string? FollowUpToken { get; set; }
        public string? BookingReceivedToken { get; set; }
        public string? AllowEditToken { get; set; }
        public string? DeclineEditToken { get; set; }
        public byte[] PdfAttachment { get; set; }
        public string PdfFileName { get; set; } = "booking-details.pdf";

    }
    public class EmailTokenDto
    {
        public string Token { get; set; }
        public string Action { get; set; } // "follow-up" atau "booking-received"
        public string BookingReference { get; set; }
        public string VendorEmail { get; set; }
        public string VendorName { get; set; }
        public string OperatorEmail { get; set; }
        public string OriginPort { get; set; }
        public string DestinationPort { get; set; }
        public string Consignee { get; set; }
        public string Consignor { get; set; }
        public string EstimatedDelivery { get; set; }
        public string BranchCode { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
    }

    public class TokenUserInfo
    {
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public string UserName { get; set; }
        public string UserFullName { get; set; }
        public string ShipmentNo { get; set; }
        public string EmailByBranch { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
