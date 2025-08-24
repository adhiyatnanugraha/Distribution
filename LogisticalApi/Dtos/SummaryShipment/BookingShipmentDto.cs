namespace LogisticalApi.Dtos.SummaryShipment
{
    public record BookingShipmentDto
    {
        public string ShipmentNo { get; init; }
        public string shipperRef { get; init; }
        public string JobNo { get; init; }
        public string Origin { get; init; }
        public string Destination { get; init; }
        public string ProductCode { get; init; }
        public string Product { get; init; }
        public DateTime ISOEtd { get; init; }
        public DateTime ISOEta { get; init; }
        public string Pack { get; init; }
        public string weight { get; init; }
        public string Volume { get; init; }
        public string Value { get; init; }
        public string LastMilestoneDesc { get; init; }
        public string Eta { get; init; }
        public string Etd { get; init; }

    }
}