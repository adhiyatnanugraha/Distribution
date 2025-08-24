namespace LogisticalApi.Dtos
{
    public class CountriesHistoryDevelopmentDto
    {
        public CountryItemID Country { get; set; }
        public List<CountryData> Data { get; set; }

    }

    public class CountryItemID
    {
        public string? Country { get; set; }
        public double? AvgCurrentRevenue { get; set; }
        public double? AvgCurrentGp { get; set; }
        public double? AvgCurrentShipment { get; set; }
        public double? AvgCurrentWeight { get; set; }
        public double? AvgCurrentVolume { get; set; }
    }

    public class CountryData
    {
        public string? Year { get; set; }
        public string? Month { get; set; }
        public ItemPeriod? Current { get; set; }
        public ItemPeriod? Previous { get; set; }
    }


}






