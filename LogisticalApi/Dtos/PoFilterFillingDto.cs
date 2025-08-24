namespace LogisticalApi.Dtos
{
    public class PoFilterFillingDto
    {
        public List<string>? Vendors { get; init; }
        public List<string>? UpdatedsBy { get; init; }
        public List<string>? FillStatuses { get; init; }
    }
}
