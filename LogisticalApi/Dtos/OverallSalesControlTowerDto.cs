namespace LogisticalApi.Dtos
{
    public class OverallSalesDto
    {
        public string Currency { get; set; } = string.Empty;
        public string UnitVolume { get; set; } = string.Empty;
        public int OverallShipment { get; set; } = 0;

        private double _overallRevenue = 0.00;
        public double OverallRevenue
        {
            get => _overallRevenue;
            set => _overallRevenue = Math.Round(value, 2);
        }

        private double _overallGP = 0.00;
        public double OverallGP
        {
            get => _overallGP;
            set => _overallGP = Math.Round(value, 2);
        }

        private double _overallVolume = 0.00;
        public double OverallVolume
        {
            get => _overallVolume;
            set => _overallVolume = Math.Round(value, 2);
        }

        private double _shipmentDiff = 0.00;
        public double ShipmentDiff
        {
            get => _shipmentDiff;
            set => _shipmentDiff = Math.Round(value, 2);
        }

        private double _gpDiff = 0.00;
        public double GPDiff
        {
            get => _gpDiff;
            set => _gpDiff = Math.Round(value, 2);
        }

        private double _revenueDiff = 0.00;
        public double RevenueDiff
        {
            get => _revenueDiff;
            set => _revenueDiff = Math.Round(value, 2);
        }

        private double _volumeDiff = 0.00;
        public double VolumeDiff
        {
            get => _volumeDiff;
            set => _volumeDiff = Math.Round(value, 2);
        }

        public List<SalesQueryResultDto> QueryResults { get; set; } = new List<SalesQueryResultDto>();
    }

    public class SalesQueryResultDto
    {
        public string Id { get; set; } = string.Empty;
        public int Shipment { get; set; } = 0;
        public double Revenue { get; set; } = 0.0;
        public double Gp { get; set; } = 0.0;
        public double Volume { get; set; } = 0.0;

        private double _percentage = 0.00;
        public double Percentage
        {
            get => _percentage;
            set => _percentage = Math.Round(value, 2);
        }
    }
}