namespace LogisticalApi.Models
{
    public record FilterColumn
    {
        public string Status { get; set; }
        public string ShipmentNo { get; set; }
        public string Shipper { get; set; }
        public string Bill { get; set; }
        public string Consignee { get; set; }
        public string LastMilestone { get; set; }
        public string DeclarationCountry { get; set; }
        public string Origin { get; set; }
        public string ETD { get; set; }
        public string ETA { get; set; }
        public string Destination { get; set; }
    }
}
