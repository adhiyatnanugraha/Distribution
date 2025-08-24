namespace LogisticalApi.Dtos
{
    public class PeriodData
    {
        private decimal _totalVolume = 0m;
        private decimal _totalRevenue = 0m;
        private decimal _totalGP = 0m;

        public decimal TotalVolume
        {
            get => _totalVolume;
            set => _totalVolume = Math.Round(value, 2);
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set => _totalRevenue = Math.Round(value, 2);
        }

        public decimal TotalGP
        {
            get => _totalGP;
            set => _totalGP = Math.Round(value, 2);
        }

        public int TotalShipment { get; set; } = 0;
    }


    public class Period
    {
        public PeriodData Nomination { get; set; } = new PeriodData();
        public PeriodData LocalAgent { get; set; } = new PeriodData();
    }

    public class HistorySplitDto
    {
        public Period LastPeriod { get; set; } = new Period();
        public Period CurrentPeriod { get; set; } = new Period();
        public Period Summary { get; set; } = new Period();
        public Period Difference { get; set; } = new Period();
    }
}