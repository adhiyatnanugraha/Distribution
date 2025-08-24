using System;

using LogisticalApi.Models;
namespace LogisticalApi.Dtos.Inquiry
{
    public class UpdateInquiryDto
    {
        public Guid NativeStaffId { get; set; }
        public Dropdown Type { get; set; }
        public string SalesRep { get; set; } 
        public Dropdown Status { get; set; } 
        public PackageDto Package { get; set; }
        public string originAddress { get; set; } 
        public string destinationAddress { get; set; } 
        public bool isConvertedOpportunity { get; set; } 
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
    }
}
