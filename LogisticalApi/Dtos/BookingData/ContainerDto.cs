using LogisticalApi.Models;

namespace LogisticalApi.Dtos.BookingData
{
    public class ContainerDto
    {
        public string ContainerNo { get; set; }
        public Dropdown Type { get; set; }
        public string Count { get; set; }
    }

}
