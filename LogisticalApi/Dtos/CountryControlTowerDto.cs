
namespace LogisticalApi.Dtos
{
    public class CountryCTDTO
    {
        public string? Name { get; set; }
        public PeriodStatus Current { get; set; } = new PeriodStatus(0, 0, 0, 0);
        public PeriodStatus Previous { get; set; } = new PeriodStatus(0, 0, 0, 0);
        public ChangesDto Changes { get; set; } = new ChangesDto();
    }
}