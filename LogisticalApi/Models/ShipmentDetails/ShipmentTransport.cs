namespace LogisticalApi.Models.ShipmentDetails
{
    public record ShipmentTransport
    {
        // * TRANSPORT
        public string TransportLeg { get; set; }
        public string TransportMode { get; set; }
        public string TransportType { get; set; }
        public string TransportParent { get; set; }
        public string TransportBill { get; set; }
        public string TransportVessel { get; set; }
        public string TransportVoyage { get; set; }
        public string TransportLoad { get; set; }
        public string TransportDischarge { get; set; }
        public string TransportDeparture { get; set; }
        public string TransportArrival { get; set; }
        public string TransportStatus { get; set; }
        public string TransportCarrier { get; set; }

    }
}
