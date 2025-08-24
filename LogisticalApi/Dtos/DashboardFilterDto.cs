namespace LogisticalApi.Dtos
{
    public class DashboardFilterDto
    {
        public string? TransportModeCode { get; set; }
        public string? ShipmentDateBy { get; set; }
        public string? StartMonth { get; set; }
        public string? EndMonth { get; set; }
        public ShipmentFilter? ShipmentFilter { get; set; }
    }
    public enum ShipmentFilter
    {
        all = 0,
        origin = 1,
        destination = 2
    } 
}
