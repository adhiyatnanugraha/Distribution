using CargowiseLibrary.UniversalShipment;

namespace LogisticalApi.Dtos.BookingData
{
    public class UpdateBookingDto
    {
        public UpdateDetailsBooking? BookingDetails { get; set; }
        public UpdateRelatedPartiesBooking? RelatedParties { get; set; }
        public IEnumerable<UpdateBookingDetailsPacklines>? Packlines { get; set; }
        public IEnumerable<UpdateContainerBooking>? Containers { get; set; }

    }

    public class UpdateDetailsBooking
    {
        public string? BookingNo { get; set; }
        public string? ShipperRef { get; set; }
        public ServiceLevel? ServiceLevel { get; set; }
        public int? OuterPacks { get; set; }
        public PackageType? OuterPacksUnit { get; set; }
        public decimal? WeightMeasure { get; set; }
        public UnitOfWeight? WeightMeasureUnit { get; set; }
        public decimal? VolumeMeasure { get; set; }
        public UnitOfVolume? VolumeMeasureUnit { get; set; }
        public decimal? ChargeableMeasure { get; set; }
        public UNLOCO? OriginPort { get; set; }
        public string? PickupRequiredBy { get; set; }
        public string? EstimatedPickup { get; set; }
        public CodeDescriptionPair? PickupEquipmentNeeded { get; set; }
        public UNLOCO? DestinationPort { get; set; }
        public string? DeliveryRequiredBy { get; set; }
        public string? EstimatedDelivery { get; set; }
        public CodeDescriptionPair? DeliveryEquipmentNeeded { get; set; }
        public IncoTerm? IncoTerm { get; set; }
        public decimal? GoodsValue { get; set; }
        public Currency? GoodsCurrency { get; set; }
        public string? AdditionalTerms { get; set; }
        public decimal? InsuranceValue { get; set; }
        public Currency? InsuranceCurrency { get; set; }
        public CodeDescriptionPair? ChargeApply { get; set; }
        public string? MarksAndNumbers { get; set; }
        public string? GoodsDescription { get; set; }
        public bool WoodenPackage { get; set; }
        public string? DangerousGoods { get; set; }
        public bool Battery { get; set; }
        public string? EmailByBranch { get; set; }
    }

    public class UpdateRelatedPartiesBooking
    {
        public UpdateRelatedPartiesAddressBooking ConsignorPickupAddress { get; set; }
        public UpdateRelatedPartiesAddressBooking ConsignorDocumentaryAddress { get; set; }
        public UpdateRelatedPartiesAddressBooking ConsigneeDeliveryAddress { get; set; }
        public UpdateRelatedPartiesAddressBooking ConsigneeDocumentaryAddress { get; set; }
        public UpdateRelatedPartiesAddressBooking? NotifyPartyAddress { get; set; }
    }

    public class UpdateRelatedPartiesAddressBooking
    {
        public string? CompanyName { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostCode { get; set; }
        public string? Country { get; set; }
        public string? Contact { get; set; }
        public string? Phone { get; set; }
        public string? Fax {  get; set; }
        public string? EmailAddress { get; set; }
    }
    public class UpdateBookingDetailsPacklines
    {
        public string? PackingLineID { get; set; }
        public long? Packs { get; set; }
        public decimal? WeightMeasureKG { get; set; }
        public UnitOfWeight? WeightMeasureUnit { get; set; }
        public string? GoodsDescription { get; set; }
        public decimal? Length { get; set; }
        public UnitOfLength? LengthMeasureUnit { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? VolumeMeasureM3 { get; set; }
        public UnitOfVolume? VolumeMeasureUnit { get; set; }
        public decimal? NumericLinePrice { get; set; }
        public Currency? PriceLineCurrency { get; set; }
        public string? MarksAndNumbers { get; set; }
        public string? HarmonisedCode { get; set; }
        public PackageType? PackageType { get; set; }

    }
    public class UpdateContainerBooking
    {
        public int? ContainerCount { get; set; }
        public ContainerContainerType? ContainerType { get; set; }
        public string? ContainerNumber { get; set; }
    }
}
