namespace LogisticalApi.Dtos
{
    //public class HistoryDevelopmentDto
    //{

    //    public string? ItemId { get; set; }
    //    public PeriodData CurrentAverage { get; set; } = new PeriodData();
    //    public PeriodData AverageDifference { get; set; } = new PeriodData();

    //    public List<HistoryDevelopmentPeriod> Current = new List<HistoryDevelopmentPeriod>();
    //    public List<HistoryDevelopmentPeriod> Previous = new List<HistoryDevelopmentPeriod>();
    //}
    //public class HistoryDevelopmentPeriod
    //{
    //    public string? Year { get; set; }
    //    public string? Month { get; set; }
    //    public PeriodData Current { get; set; } = new PeriodData();
    //    public PeriodData Previous { get; set; } = new PeriodData();
    //}

    public class HistoryDevelopmentDto
    {
        public ItemID ItemId { get; set; }
        public List<ItemData> Data { get; set; }

    }

    public class ItemID
    {
        public string? Name { get; set; }
        public double? AvgCurrentRevenue { get; set; }
        public double? AvgCurrentGp { get; set; }
        public double? AvgCurrentShipment { get; set; }
        public double? AvgCurrentVolume { get; set; }
        public double? AvgRevenueDiff { get; set; }
        public double? AvgGpDiff { get; set; }
        public double? AvgShipmentDiff { get; set; }
        public double? AvgVolumeDiff { get; set; }

    }

    public class ItemData
    {
        public string? Year { get; set; }
        public string? Month { get; set; }
        public ItemPeriod? Current { get; set; }
        public ItemPeriod? Previous { get; set; }
    }
}