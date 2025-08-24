namespace LogisticalApi.Models.ShipmentDetails
{
    public record ReferenceNumber
    {
        public Guid id { get; set; }
        public string ShipmentNo { get; set; }
        public string Organization { get; set; }
        public string UnivShipment_id { get; set; }
        public List<ReferenceDetails> ReferenceDetails { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string DeletedBy { get; set; }
    }
}
