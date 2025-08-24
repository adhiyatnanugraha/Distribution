namespace LogisticalApi.Models
{
    public class FilterBooking
    {
        public string? BookingNo { get; init; }
        public string? shipperRef { get; init; }
        public string? Description { get; init; }
        public string? JobNo { get; init; }
        public string? Origin { get; init; }
        public string? Destination { get; init; }
        public string? LastMilestoneDesc { get; init; }
        public string? ETA { get; init; }
        public string? ETD { get; init; }
    }
}
