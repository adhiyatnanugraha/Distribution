namespace LogisticalApi.Dtos
{
    public class OverviewRelatedKeyFigureDto
    {
        public RelatedKeyFigurePeriodData Current { get; set; } = new RelatedKeyFigurePeriodData();
        public RelatedKeyFigurePeriodData Previous { get; set; } = new RelatedKeyFigurePeriodData();
        public RelatedKeyFigureChangesPeriodData Change { get; set; } = new RelatedKeyFigureChangesPeriodData();
    }

    public class RelatedKeyFigurePeriodData
    {
        private decimal _revenue = 0m;

        private decimal _gp = 0m;

        private decimal _gpMargin = 0m;


        private decimal _volumeSeaFCL = 0m;

        private decimal _volumeSeaLCL = 0m;

        private decimal _volumeRaiFCL = 0m;

        private decimal _volumeRaiLCL = 0m;

        private decimal _volumeRoad = 0m;

        private decimal _weightAir = 0m;


        public decimal Revenue
        {
            get => _revenue;
            set => _revenue = Math.Round(value, 2);
        }



        public decimal GP
        {
            get => _gp;
            set => _gp = Math.Round(value, 2);
        }


        public decimal GPMargin
        {
            get => _gpMargin;
            set => _gpMargin = Math.Round(value, 2);
        }

        public decimal VolumeSeaFCL
        {
            get => _volumeSeaFCL;
            set => _volumeSeaFCL = Math.Round(value, 2);
        }

        public decimal VolumeSeaLCL
        {
            get => _volumeSeaLCL;
            set => _volumeSeaLCL = Math.Round(value, 2);
        }

        public decimal VolumeRaiFCL
        {
            get => _volumeRaiFCL;
            set => _volumeRaiFCL = Math.Round(value, 2);
        }

        public decimal VolumeRaiLCL
        {
            get => _volumeRaiLCL;
            set => _volumeRaiLCL = Math.Round(value, 2);
        }

        public decimal VolumeRoad
        {
            get => _volumeRoad;
            set => _volumeRoad = Math.Round(value, 2);
        }

        public decimal WeightAir
        {
            get => _weightAir;
            set => _weightAir = Math.Round(value, 2);
        }

        public int Shipment { get; set; } = 0;

    }

    public class RelatedKeyFigureChangesPeriodData
    {
        private decimal _revenue = 0m;
        private decimal _revPercent = 0m;
        private decimal _gp = 0m;
        private decimal _gpPercent = 0m;
        private decimal _gpMargin = 0m;
        private decimal _gpMarginPercent = 0m;

        private decimal _volumeSeaFCL = 0m;
        private decimal _volumeSeaFCLPercent = 0m;
        private decimal _volumeSeaLCL = 0m;
        private decimal _volumeSeaLCLPercent = 0m;
        private decimal _volumeRaiFCL = 0m;
        private decimal _volumeRaiFCLPercent = 0m;
        private decimal _volumeRaiLCL = 0m;
        private decimal _volumeRaiLCLPercent = 0m;
        private decimal _volumeRoad = 0m;
        private decimal _volumeRoadPercent = 0m;
        private decimal _weightAir = 0m;
        private decimal _weightAirPercent = 0m;
        private decimal _shipmentPercent = 0m;

        public decimal Revenue
        {
            get => _revenue;
            set => _revenue = Math.Round(value, 2);
        }

        public decimal RevenuePercent
        {
            get => _revPercent;
            set => _revPercent = Math.Round(value, 2);
        }

        public decimal GP
        {
            get => _gp;
            set => _gp = Math.Round(value, 2);
        }

        public decimal GPPercent
        {
            get => _gpPercent;
            set => _gpPercent = Math.Round(value, 2);
        }
        public decimal GPMargin
        {
            get => _gpMargin;
            set => _gpMargin = Math.Round(value, 2);
        }
        public decimal GPMarginPercent
        {
            get => _gpMarginPercent;
            set => _gpMarginPercent = Math.Round(value, 2);
        }
        public decimal VolumeSeaFCL
        {
            get => _volumeSeaFCL;
            set => _volumeSeaFCL = Math.Round(value, 2);
        }
        public decimal VolumeSeaFCLPercent
        {
            get => _volumeSeaFCLPercent;
            set => _volumeSeaFCLPercent = Math.Round(value, 2);
        }
        public decimal VolumeSeaLCL
        {
            get => _volumeSeaLCL;
            set => _volumeSeaLCL = Math.Round(value, 2);
        }
        public decimal VolumeSeaLCLPercent
        {
            get => _volumeSeaLCLPercent;
            set => _volumeSeaLCLPercent = Math.Round(value, 2);
        }
        public decimal VolumeRaiFCL
        {
            get => _volumeRaiFCL;
            set => _volumeRaiFCL = Math.Round(value, 2);
        }
        public decimal VolumeRaiFCLPercent
        {
            get => _volumeRaiFCLPercent;
            set => _volumeRaiFCLPercent = Math.Round(value, 2);
        }
        public decimal VolumeRaiLCL
        {
            get => _volumeRaiLCL;
            set => _volumeRaiLCL = Math.Round(value, 2);
        }
        public decimal VolumeRaiLCLPercent
        {
            get => _volumeRaiLCLPercent;
            set => _volumeRaiLCLPercent = Math.Round(value, 2);
        }
        public decimal VolumeRoad
        {
            get => _volumeRoad;
            set => _volumeRoad = Math.Round(value, 2);
        }
        public decimal VolumeRoadPercent
        {
            get => _volumeRoadPercent;
            set => _volumeRoadPercent = Math.Round(value, 2);
        }
        public decimal WeightAir
        {
            get => _weightAir;
            set => _weightAir = Math.Round(value, 2);
        }
        public decimal WeightAirPercent
        {
            get => _weightAirPercent;
            set => _weightAirPercent = Math.Round(value, 2);
        }
        public int Shipment { get; set; } = 0;
        public decimal ShipmentPercent
        {
            get => _shipmentPercent;
            set => _shipmentPercent = Math.Round(value, 2);
        }
    }
}
