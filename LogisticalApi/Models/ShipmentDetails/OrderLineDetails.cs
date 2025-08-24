namespace LogisticalApi.Models.ShipmentDetails
{
    public record OrderLineDetails
    {
        public string OrderNumber { get; set; }
        public string SplitNumber { get; set; }
        public string TransportMode { get; set; }
        public string Supplier { get; set; }
        public string Buyer { get; set; }
        public string ControllingCustomer { get; set; }
        public string Status { get; set; }
        public DateTime OrderDate { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Packs { get; set; }
        public string Volume { get; set; }
        public string Weight { get; set; }
        
    }
}
