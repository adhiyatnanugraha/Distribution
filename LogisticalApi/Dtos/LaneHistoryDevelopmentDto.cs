namespace LogisticalApi.Dtos
{
    public class LaneHistoryDevelopmentDto
    {
        public LaneItemID Lane { get; set; }
        public List<LaneData> Data { get; set; }

    }

    public class LaneItemID
    {
        public string? Lane { get; set; }
        public double? AvgCurrentRevenue { get; set; }
        public double? AvgCurrentGp { get; set; }
        public double? AvgCurrentShipment { get; set; }
        public double? AvgCurrentWeight { get; set; }
        public double? AvgCurrentVolume { get; set; }
    }

    public class LaneData
    {
        public string? Year { get; set; }
        public string? Month { get; set; }
        public ItemPeriod? Current { get; set; }
        public ItemPeriod? Previous { get; set; }
    }


}






