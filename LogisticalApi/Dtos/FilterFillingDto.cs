namespace LogisticalApi.Dtos
{
    public class FilterFillingDto
    {
        public string[] Shipper { get; init; }
        public string[] ShipmentNo { get; init; }
        public string[] Bill { get; init; }
        public string[] Consignee { get; init; }
        public string[] LastMilestone { get; init; }
        public string[] Origin { get; init; }
        public DateTime[] ETD { get; init; }
        public DateTime[] ETA { get; init; }
        public string[] Destination { get; init; }
        public string[] StatusId { get; init; }
        public string[] DeclarationCountry { get; init; }
    }
}
