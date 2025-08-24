namespace LogisticalApi.Dtos
{
    public class ControlTowerFilterDto
    {
        public DataCategory? DataCategory { get; set; }
        public ShipmentEvent? ShipmentEvent { get; set; }
        public string? Company { get; set; }
        public string? TransportMode { get; set; }
        public string? ContainerMode { get; set; }

    }

    public class DataCategory
    {
        public bool Shipments { get; set; }
        public bool Revenue { get; set; }
        public bool GrossProfit { get; set; }
        public bool Volume { get; set; }
    }
    public class ShipmentEvent
    {
        public bool IMP { get; set; }
        public bool EXP { get; set; }
        public bool CrossTrade { get; set; }
        public bool Domestic { get; set; }
    }
}
