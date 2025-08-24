using LogisticalApi.Models;

namespace LogisticalApi.Dtos.BookingData
{
    public class PickupFromDto
    {
        public Dropdown CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyPostalCode { get; set; }
        public string CompanyCity { get; set; }
        public string CompanyState { get; set; }
        public string CompanyCountry { get; set; }
        public Dropdown ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ConsignorFax { get; set; }
        public string ConsignorEmail { get; set; }
        public string ConsignorOrigin { get; set; }
        public string ConsignorPort { get; set; }
        public string SavePickupAddress { get; set; }
    }
}
