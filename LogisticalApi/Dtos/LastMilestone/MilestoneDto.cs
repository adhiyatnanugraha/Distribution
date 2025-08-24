namespace LogisticalApi.Dtos.LastMilestone
{
    public class MilestoneDto
    {
        public string ShipmentNo { get; init; }
        public string Organization { get; init; }
        public string parentNo { get; init; }
        public string Description { get; init; }
        public string EstimatedDate { get; init; }
        public string ActualDate { get; init; }
        public string Status { get; init; }
    }

    public class LoglinesMilestoneDto
    {
        public DateTime? ActualDate { get; set; }
        public string Description { get; set; }
        public DateTime? Estimated { get; set; }
        public string Status { get; set; }

    }
}
