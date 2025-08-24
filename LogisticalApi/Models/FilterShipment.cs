namespace LogisticalApi.Models
{
    public record FilterShipment
    {
        public string FilterName { get; set; }
        public string FilterType { get; set; }
        public string Value { get; set; }
        public string Value2 { get; set; }
    }
}
