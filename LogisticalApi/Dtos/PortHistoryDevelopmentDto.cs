namespace LogisticalApi.Dtos
{
    public class PortHistoryDevelopmentDto
    {
        public PortItemID Port { get; set; }
        public List<PortData> Data { get; set; }

    }

    public class PortItemID
    {
        public string? Port { get; set; }
        public double? AvgCurrentRevenue { get; set; }
        public double? AvgCurrentGp { get; set; }
        public double? AvgCurrentShipment { get; set; }
        public double? AvgCurrentWeight { get; set; }
        public double? AvgCurrentVolume { get; set; }
    }

    public class PortData
    {
        public string? Year { get; set; }
        public string? Month { get; set; }
        public ItemPeriod? Current { get; set; }
        public ItemPeriod? Previous { get; set; }
    }


}






