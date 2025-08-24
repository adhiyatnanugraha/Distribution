namespace LogisticalApi.Models.ShipmentDetails
{
    public class LastMilestonesDetail
    {
        public Guid Id { get; set; }
        public string ShipmentNo { get; set; }
        public string Organization { get; set; }
        public string UnivShipment_id { get; set; }
        public List<ShipmentMilestones> Details { get; set; }
        public DateTime LastMilestonesCreated { get; set; }
        public DateTime LastMilestonesUpdated { get; set; }
        public string LastMilestonesCreatedBy { get; set; }
        public string LastMilestonesUpdatedBy { get; set; }
        public bool isDeleted { get; set; }
    }
}
