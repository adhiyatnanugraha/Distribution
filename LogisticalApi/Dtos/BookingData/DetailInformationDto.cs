using LogisticalApi.Models;

namespace LogisticalApi.Dtos.BookingData
{
    public class DetailInformationDto
    {
        public Dropdown Mode { get; set; }
        public string ShipperRef { get; set; }
        public string OrderNumber { get; set; }
        public string DetailGoodsDescription { get; set; }
        public string GoodDescription { get; set; }
        public string Message { get; set; }
    }
}
