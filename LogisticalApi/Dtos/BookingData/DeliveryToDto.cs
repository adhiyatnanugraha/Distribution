using LogisticalApi.Models;

namespace LogisticalApi.Dtos.BookingData
{
    public class DeliveryToDto
    {
        public Dropdown CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyPostalCode { get; set; }
        public string CompanyCity { get; set; }
        public string CompanyState { get; set; }
        public string CompanyCountry { get; set; }
        public Dropdown ConsigneeName { get; set; }
        public string ConsigneePhone { get; set; }
        public string ConsigneeFax { get; set; }
        public string ConsigneeEmail { get; set; }
        public string ConsigneePort { get; set; }
        public string SavePickupAddress { get; set; }
    }
}
