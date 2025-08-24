using System;

namespace LogisticalApi.Dtos.Contact
{
    public class UpdateContactDto
    {
        public Guid OrganizationId { get; set; }
        public string JobTitle { get; set; } 
        public string Name { get; set; } 
        public string Email { get; set; } 
        public string Phone { get; set; } 
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
    }
}
