namespace LogisticalApi.Dtos
{

    public class ShipmentFilterDetailDto
    {
        public string? ShipmentId { get; set; }
        public string? ETAStart { get; set; }
        public string? ETAEnd { get; set; }
        public string? ETDStart { get; set; }
        public string? ETDEnd { get; set; }

        public string? ATAStart { get; set; }
        public string? ATAEnd { get; set; }
        public string? ATDStart { get; set; }
        public string? ATDEnd { get; set; }
        public string? SortBy { get; set; }
        public List<string>? Transport { get; set; }
        public List<string>? Origin { get; set; }
        public List<string>? Destination { get; set; }
        public List<string>? Consignee { get; set; }
        public List<string>? Shipper { get; set; }
    }
}
