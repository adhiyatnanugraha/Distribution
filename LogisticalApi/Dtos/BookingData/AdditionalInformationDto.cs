using LogisticalApi.Models;

namespace LogisticalApi.Dtos.BookingData
{
    public class AdditionalInformationDto
    {
        public string EstimatedPickupDate { get; set; }
        public string EstimatedPickupTime { get; set; }
        public string PickupRequiredByDate { get; set; }
        public string PickupRequiredByTime { get; set; }
        public string PickupRequiredBy { get; set; }
        public string EstimatedDeliveryDate { get; set; }
        public string EstimatedDeliveryTime { get; set; }
        public string DeliveryRequiredByDate { get; set; }
        public string DeliveryRequiredByTime { get; set; }
        public string DeliveryRequiredBy { get; set; }
        public string MarksAndNumbers { get; set; }
        public string SpecialInstruction { get; set; }
        public Dropdown ServiceLevel { get; set; }
        public Dropdown Incoterm { get; set; }
        public Dropdown ChargesApply { get; set; }
        public Dropdown ReleasetType { get; set; }
        public Dropdown OnBoard { get; set; }
    }

}
