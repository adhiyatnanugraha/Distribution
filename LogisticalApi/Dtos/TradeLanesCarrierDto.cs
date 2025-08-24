namespace LogisticalApi.Dtos
{
    public class TradeLanesCarrierDto
    {
        private decimal _overallVolume;
        private decimal _overallRevenue;
        private decimal _overallGP;
        private decimal _lastVolume;
        private decimal _lastShipment;
        private decimal _lastGP;
        private decimal _lastRevenue;
        private decimal _overallVolumeDifference;
        private decimal _overallRevenueDifference;
        private decimal _overallGPDifference;
        private decimal _overallShipmentDifference;

        public int OverallShipment { get; set; } = 0;
        public decimal OverallVolume
        {
            get => _overallVolume;
            set => _overallVolume = Math.Round(value, 2);
        }
        public decimal OverallRevenue
        {
            get => _overallRevenue;
            set => _overallRevenue = Math.Round(value, 2);
        }
        public decimal OverallGP
        {
            get => _overallGP;
            set => _overallGP = Math.Round(value, 2);
        }
        public decimal LastVolume
        {
            get => _lastVolume;
            set => _lastVolume = Math.Round(value, 2);
        }
        public decimal LastShipment
        {
            get => _lastShipment;
            set => _lastShipment = Math.Round(value, 2);
        }
        public decimal LastGP
        {
            get => _lastGP;
            set => _lastGP = Math.Round(value, 2);
        }
        public decimal LastRevenue
        {
            get => _lastRevenue;
            set => _lastRevenue = Math.Round(value, 2);
        }
        public decimal OverallVolumeDifference
        {
            get => _overallVolumeDifference;
            set => _overallVolumeDifference = Math.Round(value, 2);
        }
        public decimal OverallShipmentDifference
        {
            get => _overallShipmentDifference;
            set => _overallShipmentDifference = Math.Round(value, 2);
        }
        public decimal OverallGPDifference
        {
            get => _overallGPDifference;
            set => _overallGPDifference = Math.Round(value, 2);
        }
        public decimal OverallRevenueDifference
        {
            get => _overallRevenueDifference;
            set => _overallRevenueDifference = Math.Round(value, 2);
        }
        public List<QueryResultDto> QueryResults { get; set; } = new List<QueryResultDto>();
    }

    public class QueryResultDto
    {
        private decimal _totalVolumeCurrentPeriod;
        private decimal _totalVolumeLastPeriod;
        private decimal _totalRevenueCurrentPeriod;
        private decimal _totalRevenueLastPeriod;
        private decimal _totalGPCurrentPeriod;
        private decimal _totalGPLastPeriod;
        private decimal _percentageVolumeCurrentPeriod;
        private decimal _percentageVolumeLastPeriod;
        private decimal _percentageShipmentCurrentPeriod;
        private decimal _percentageShipmentLastPeriod;
        private decimal _percentageGPCurrentPeriod;
        private decimal _percentageGPLastPeriod;
        private decimal _percentageRevenueCurrentPeriod;
        private decimal _percentageRevenueLastPeriod;

        public string Id { get; set; } = string.Empty;

        public decimal TotalVolumeCurrentPeriod
        {
            get => _totalVolumeCurrentPeriod;
            set => _totalVolumeCurrentPeriod = Math.Round(value, 2);
        }

        public decimal TotalVolumeLastPeriod
        {
            get => _totalVolumeLastPeriod;
            set => _totalVolumeLastPeriod = Math.Round(value, 2);
        }

        public int TotalShipmentCurrentPeriod { get; set; } = 0;
        public int TotalShipmentLastPeriod { get; set; } = 0;

        public decimal TotalRevenueCurrentPeriod
        {
            get => _totalRevenueCurrentPeriod;
            set => _totalRevenueCurrentPeriod = Math.Round(value, 2);
        }

        public decimal TotalRevenueLastPeriod
        {
            get => _totalRevenueLastPeriod;
            set => _totalRevenueLastPeriod = Math.Round(value, 2);
        }
        public decimal TotalGPCurrentPeriod
        {
            get => _totalGPCurrentPeriod;
            set => _totalGPCurrentPeriod = Math.Round(value, 2);
        }

        public decimal TotalGPLastPeriod
        {
            get => _totalGPLastPeriod;
            set => _totalGPLastPeriod = Math.Round(value, 2);
        }

        public decimal PercentageVolumeCurrentPeriod
        {
            get => _percentageVolumeCurrentPeriod;
            set => _percentageVolumeCurrentPeriod = Math.Round(value, 2);
        }

        public decimal PercentageVolumeLastPeriod
        {
            get => _percentageVolumeLastPeriod;
            set => _percentageVolumeLastPeriod = Math.Round(value, 2);
        }

        public decimal PercentageShipmentCurrentPeriod
        {
            get => _percentageShipmentCurrentPeriod;
            set => _percentageShipmentCurrentPeriod = Math.Round(value, 2);
        }

        public decimal PercentageShipmentLastPeriod
        {
            get => _percentageShipmentLastPeriod;
            set => _percentageShipmentLastPeriod = Math.Round(value, 2);
        }
        public decimal PercentageGPCurrentPeriod
        {
            get => _percentageGPCurrentPeriod;
            set => _percentageGPCurrentPeriod = Math.Round(value, 2);
        }

        public decimal PercentageGPLastPeriod
        {
            get => _percentageGPLastPeriod;
            set => _percentageGPLastPeriod = Math.Round(value, 2);
        }
        public decimal PercentageRevenueCurrentPeriod
        {
            get => _percentageRevenueCurrentPeriod;
            set => _percentageRevenueCurrentPeriod = Math.Round(value, 2);
        }

        public decimal PercentageRevenueLastPeriod
        {
            get => _percentageRevenueLastPeriod;
            set => _percentageRevenueLastPeriod = Math.Round(value, 2);
        }
    }
}