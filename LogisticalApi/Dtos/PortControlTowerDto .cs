
namespace LogisticalApi.Dtos
{
    public class PortCTDTO
    {
        public string? Name { get; set; }
        public PeriodStatus Current { get; set; }
        public PeriodStatus Previous { get; set; }
        public ChangesDto Changes { get; set; }
    }
}