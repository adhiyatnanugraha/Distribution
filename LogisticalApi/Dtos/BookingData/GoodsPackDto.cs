using LogisticalApi.Models;

namespace LogisticalApi.Dtos.BookingData
{
    public class GoodsPackDto
    {
        public string Pieces { get; set; }
        public Dropdown PackType { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
        public Dropdown Ud { get; set; }
        public string Weight { get; set; }
        public Dropdown Uq { get; set; }
        public string Volume { get; set; }
        public string Description { get; set; }
        public string MarksAndNumbers { get; set; }
        public string Product { get; set; }
    }

}
