namespace LogisticalApi.Models.ShipmentDetails
{
    public record ReferenceDetails
    {
        public string Country { get; set; }
        public string NumberType { get; set; }
        public string Number { get; set; }
        public string TypeDescription { get; set; }
    }
}
