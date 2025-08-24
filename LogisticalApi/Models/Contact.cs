using System;

namespace LogisticalApi.Models
{
    public record Contact
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public string JobTitle { get; set; } 
        public string Name { get; set; } 
        public string Email { get; set; } 
        public string Phone { get; set; } 
        public DateTime CreatedAt { get; init; }
        public string CreatedBy { get; init; }
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
