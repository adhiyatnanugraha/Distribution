using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Dtos.BookingData
{
    public class BookingFilterDto
    {
        public bool IsGenerateReport { get; set; } = false;
        public List<string>? Consignee { get; set; }
        public List<string>? Shipper { get; set; }
        public List<string>? Search { get; set; }
        public List<string>? Origin { get; set; }
        public List<string>? Destination { get; set; }
        public List<string>? OrderNumber { get; set; }
        public List<string>? ShipperRef { get; set; }
        public List<string>? GoodsDescription { get; set; }
        public List<BookingFilterRange<long>>? Pack { get; set; }
        public List<BookingFilterRange<DateTime>>? SubmittedDateTime { get; set; }
    }

    public class BookingFilterRange<T>
    {
        public T Min { get; set; }
        public T Max { get; set; }
    }
}
