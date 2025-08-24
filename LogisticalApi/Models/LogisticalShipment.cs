namespace LogisticalApi.Models
{
    public class LogisticalShipment
    {
        public string ShipmentID { get; set; }
        public string Transport { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Shipper { get; set; }
        public string Consignee { get; set; }
        public string ETD { get; set; }
        public string ETA { get; set; }
        public string ATA { get; set; }
        public string ATD { get; set; }
        public decimal Weight { get; set; }
        public string UW { get; set; }
        public decimal Volume { get; set; }
        public string UV { get; set; }
        public string HouseBill { get; set; }
        public decimal Chargeable { get; set; }
        public decimal GoodValue { get; set; }
        public string GoodValueCurrency { get; set; }
        public string ContainerMode { get; set; }
        public string ShipmentType { get; set; }
        public string ContainerType { get; set; }
        public string VoyageOrFlight { get; set; }
        public string WV { get; set; }
        public int Inners { get; set; }
        public string InnersType { get; set; }
        public decimal InsuranceValue { get; set; }
        public string InsuranceValueCurrency { get; set; }
        public string Description { get; set; }
        public string MarksAndNumber { get; set; }
        public string Incoterm { get; set; }
        public string AdditionalTerm { get; set; }
        public string SupplierInvoice { get; set; } 
        public string RouteCode { get; set; } = string.Empty;
        public decimal SpotRate { get; set; }
        public string SpotRateCurrency { get; set; }
        public string ServiceLevel { get; set; }
        public string EntryDetails { get; set; }
        public string IssueDate { get; set; }
        public string ExpiryDate { get; set; }
        public string ReleaseType { get; set; }
        public string ChargeApply { get; set; }
        public int Packs { get; set; }
        public string PacksType { get; set; }
        public string ScreeningStatus { get; set; }
        public string ShipmentStatus { get; set; }
        public string Phase { get; set; }
        public string EfreightStatus { get; set; }
        public decimal Size { get; set; }
        public IEnumerable<LogisticalShipmentMilestone> Milestone { get; set; }
        public IEnumerable<LogisticalShipmentGoodOrPacks> GoodOrPacks { get; set; }
        public IEnumerable<LogisticalContainers> Containers { get; set; }
        public IEnumerable<dynamic> PoAttached { get; set; }
        public IEnumerable<LogisticalShipmentTransport> Transports { get; set; }
        public IEnumerable<LogisticalAddressDetail> AddressDetails { get; set; }
        public IEnumerable<EDocumentation> EDocumentationDetails { get; set; }
        public IEnumerable<LogisticalRelatedInvoice> relatedInvoices { get; set; }

    }

    public class LogisticalShipmentMilestone
    {
        public string Description { get; set; }
        public string ParrentJob { get; set; }
        public int Sequence { get; set; }
        public string EventCode { get; set; }
        public string EstimatedDate { get; set; }
        public string ActualStart { get; set; }
        public string ConditionReference { get; set; }
        public string ConditionType { get; set; }
        public string Leg { get; set; }
        public string Mode { get; set; }
        public string Parent { get; set; }
        public string Bill { get; set; }
        public string Vessel { get; set; }
    }
    public class LogisticalShipmentGoodOrPacks
    {
        public long Pieces { get; set; }
        public string PackType { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string UD { get; set; }
        public decimal Weight { get; set; }
        public string UW { get; set; }
        public decimal Volume { get; set; }
        public string UV { get; set; }
        public string Description { get; set; }
        public string MarksAndNumber { get; set; }
        public string Action { get; set; }
    }

    public class LogisticalContainers
    {
        public string ContainerNo { get; set; }
        public string ShipmentNo { get; set; }
        public string SealNo { get; set; }
        public string ContainerType { get; set; }
        public string ContainerMode { get; set; }
        public string EmptyReturnedOn { get; set; }
        public decimal TareWeight { get; set; }
        public decimal GoodWeight { get; set; }
        public string DeliveryMode { get; set; }
        public string EstDelivery { get; set; }
        public string EstReturn { get; set; }
        public string ActReturn { get; set; }
        public string ContainerParkEmptyReturnGateIn { get; set; }
    }

    public class LogisticalShipmentEDocumentation
    {
        public string DateAdded { get; set; }
        public string DocumentType { get; set; }
        public string FileName { get; set; }
        public string Description { get; set; }
        public string ProgDescription { get; set; }
        public string SystemGenerated { get; set; }
        public string Deleted { get; set; }
    }

    public class LogisticalShipmentTransport
    {
        public byte LegOrder { get; set; }
        public string TransportMode { get; set; }
        public string LegType { get; set; }
        public string ForwardingConsole { get; set; }
        public string WaybillNumber { get; set; }
        public string VesselName { get; set; }
        public string VoyageFlightNo { get; set; }
        public string PortOfLoading { get; set; }
        public string PortOfDischarge { get; set; }
        public string ETD { get; set; }
        public string ETA { get; set; }
        public string ATA { get; set; }
        public string ATD { get; set; }
        public string BookingStatus { get; set; }
        public string Carrier { get; set; }
    }
}
public class LogisticalAddressDetail
{
    public string CompanyName { get; set; }
    public List<string> Address { get; set; }
    public string AddressType { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Fax { get; set; }

}

public class LogisticalRelatedInvoice
{
    public string InvoiceNumber { get; set; }
    public string Issue { get; set; }
    public string Type { get; set; }
    public string Terms { get; set; }
    public string InvDate { get; set; }
    public string DueDate { get; set; }
    public string Currency { get; set; }
    public decimal Amount { get; set; }
    public decimal OutstandingAmount { get; set; }
    public string PaidDate { get; set; }
}
