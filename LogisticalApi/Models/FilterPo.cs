namespace LogisticalApi.Models
{
    public class FilterPo
    {
        public string? PoNo { get; init; }
        public List<string>? Vendors { get; init; }
        public List<string>? Consignees { get; init; }
        public List<string>? Shippers { get; init; }
        public List<string>? Creators { get; init; }
        public List<string>? FillStatuses { get; init; }
        public string? Status { get; init; }
        public List<string>? Statuses { get; init; }
        public List<string>? Updaters { get; init; }
        public DateTime? PoDateFrom { get; init; }
        public DateTime? PoDateTo { get; init; }
    }
}
