using System;

namespace LogisticalApi.Models.Opportunity
{
    public class Opportunity
    {
        public Guid Id { get; set; }
        public Guid? OpportunityId { get; set; }
        public Guid InquiryId { get; set; }
        public string Description { get; set; } 
        public string ProductType { get; set; } 
        public string SalesType { get; set; } 
        public string LastQuotedDate { get; set; } 
        public string Status { get; set; } 
        public string Outcome { get; set; } 
        public string Stage { get; set; } 
        public DateTime EstimatedCloseDate { get; set; } 
        public DateTime CloseDate { get; set; } 
        public Guid NativeOrganizationId { get; set; } 
        public string DetailsNote { get; set; } 
        public string PrimarySalesPerson { get; set; } 
        public string AssignedOffice { get; set; } 
        public string EstimatedValue { get; set; } 
        public string EstimatedValueCurrency { get; set; } 
        public DateTime CreatedAt { get; init; }
        public string CreatedBy { get; init; }
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
