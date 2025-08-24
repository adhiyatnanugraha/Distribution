namespace LogisticalApi.Dtos
{
    public class MilestoneDateDifferenceDto
    {
        public int TotalShipment { get; set; } = 0;
        public int TotalDelayed { get; set; } = 0;
        public MilestoneDateDifferenceItemDto OnTime { get; set; } = new MilestoneDateDifferenceItemDto();
        public MilestoneDateDifferenceItemDto OneTwoDays { get; set; } = new MilestoneDateDifferenceItemDto();
        public MilestoneDateDifferenceItemDto ThreeSevenDays { get; set; } = new MilestoneDateDifferenceItemDto();
        public MilestoneDateDifferenceItemDto SevenFourteenDays { get; set; } = new MilestoneDateDifferenceItemDto();
        public MilestoneDateDifferenceItemDto FourteenThirtyOneDays { get; set; } = new MilestoneDateDifferenceItemDto();
        public MilestoneDateDifferenceItemDto MorethanAMonth { get; set; } = new MilestoneDateDifferenceItemDto();
    }

    public class MilestoneDateDifferenceItemDto
    {
        private decimal _value = 0.00m;
        private decimal _persentage = 0.00m;

        public decimal Value
        {
            get => _value;
            set => _value = Math.Round(value, 2);
        }

        public decimal Persentage
        {
            get => _persentage;
            set => _persentage = Math.Round(value, 2);
        }
    }
}
