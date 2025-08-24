namespace LogisticalApi.Models
{
    public class Communication
    {
        public Guid Id { get; set; }
        public Guid InquiryId { get; set; }
        public Guid OpportunityId { get; set; }
        public Guid NativeOrganizationId { get; set; }
        public string PrimaryContact { get; set; }
        public string Method { get; set; }
        public string Subject { get; set; }
        public string Purpose { get; set; }
        public string Status { get; set; }
        public string StaffCoordinator { get; set; }
        public string Location { get; set; }
        public DateTime ScheduleDate { get; set; }
        public DateTime ActualDate { get; set; }
        public string Duration { get; set; }
        public string InternalNotes { get; set; }
        public string FollowUpNotes { get; set; }
        public bool IsReminder { get; set; }
        public DateTime CreatedAt { get; init; }
        public string CreatedBy { get; init; }
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
