using System;
using LogisticalApi.Dtos.Inquiry;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Models.Inquiry
{
    public record Inquiry
    {
        public Guid Id { get; set; }
        public Guid NativeStaffId { get; set; }
        public CargowiseNativeStaff[] NativeStaffData { get; set; }
        public Dropdown Type { get; set; }
        public string SalesRep { get; set; } 
        public Dropdown Status { get; set; } 
        public PackageDto Package { get; set; } 
        public string originAddress { get; set; } 
        public string destinationAddress { get; set; } 
        public bool isConvertedOpportunity { get; set; } 
        public DateTime CreatedAt { get; init; }
        public string CreatedBy { get; init; }
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
