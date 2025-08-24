
namespace LogisticalApi.Dtos
{
    public class SalesCTDTO
    {
        public string? Name { get; set; }
        public PeriodStatus Current { get; set; } = new PeriodStatus(0, 0, 0, 0);
        public PeriodStatus Previous { get; set; } = new PeriodStatus(0, 0, 0, 0);
        public ChangesDto Changes { get; set; } = new ChangesDto();
        public double? RevPercentage { get; set; }
        public double? GpPercentage { get; set; }
        public double? VolPercentage { get; set; }
        public double? AvgGpPerShipment { get; set; }
    }
}