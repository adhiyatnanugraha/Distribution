namespace LogisticalApi.Models
{
    public record BookingData
    {
        public Guid Id { get; set; }
        public string User_id { get; set; }
        public string[] Column { get; set; }
        public string[] Mode { get; set; }
        public string[] ShipperCODAmount { get; set; }
        public string[] ContainerTable_Type { get; set; }
        public string[] PacksTable_PackType { get; set; }
        public string[] PacksTable_UD_Height { get; set; }
        public string[] PacksTable_UQ_Volume { get; set; }
        public string[] PacksTable_Product_Description_UQ { get; set; }
        public string[] PacksTable_UQ_Weight { get; set; }
        public string[] PickupEquipment { get; set; }
        public string[] CartageDropMode { get; set; }
        public string[] ServiceLevel { get; set; }
        public string[] ChargesApply { get; set; }
        public string[] ReleaseType { get; set; }
        public string[] OnBoard { get; set; }
        public string[] ReferenceNumbers_NumberType { get; set; }
        public string[] PaymentTerm { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? DeletedBy { get; set; }
    }
}
