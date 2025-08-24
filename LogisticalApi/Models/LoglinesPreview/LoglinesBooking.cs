using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos.LastMilestone;

namespace LogisticalApi.Models
{
    public class LoglinesBooking
    {
        public string BookingNo { get; set; }
        public string Status { get; set; }
        public string? GoodsDescription { get; set; }
        public string? ShippersRef { get; set; }
        public string? OriginPort { get; set; }
        public string? DestinationPort { get; set; }
        public int Packs { get; set; }
        public string? WeightMeasureKG { get; set; }
        public string? VolumeMeasureM3 { get; set; }
        public string? MasterBill { get; set; }
        public string? LoadPortArrivalConsol { get; set; }
        public string? DischargePortArrivalConsol { get; set; }
        public string? ConsignorName { get; set; }
        public string? ConsigneeName { get; set; }
        public string? ETDArrivalConsol { get; set; }
        public string? ETDInternationalArrivalConsol { get; set; }
        public string? SystemLastEdit { get; set; }
        public bool FlagsCanceledStatus { get; set; }
        public bool FlagsDirect { get; set; }
        public string? DatesIssueDate { get; set; }
    }

    public class LoglinesBookingDetails
    {
        public LoglinesBookingDetailsOrigin DetailsOrigin { get; set; }
        public LoglinesBookingDetailsDestination DetailsDestination { get; set; }
        public IEnumerable<LoglinesBookingDetailsShipmentDetails> ShipmentDetails { get; set; }
        public LoglinesBookingDetailsCharges DetailsCharges { get; set; }
        public LoglinesBookingDetailsRelatedParties RelatedParties { get; set; }
        public IEnumerable<LoglinesBookingDetailsContainers> DetailsContainers { get; set; }
        public IEnumerable<LoglinesBookingDetailsPacklines> DetailsPacklines { get; set; }
        public IEnumerable<LoglinesMilestoneDto> Milestones { get; set; }
    }
    public class LoglinesBookingDetailsRelatedParties
    {
        public LoglinesBookingAddress ConsignorPickupAddress { get; set; }
        public LoglinesBookingAddress ConsignorDocumentaryAddress { get; set; }
        public LoglinesBookingAddress ConsigneePickupAddress { get; set; }
        public LoglinesBookingAddress ConsigneeDocumentaryAddress { get; set; }
    }
    
    public class LoglinesBookingDetailsOrigin
    {
        public CodeDescriptionPair? OriginPort { get; set; }
        public string? EstimatedPickup { get; set; }
        public string? PickupRequiredBy { get; set; }
        public CodeDescriptionPair? PickupEquipmentNeeded { get; set; }
        public string? PortTransportAdvised { get; set; }
        public string? ActualPickup { get; set; }
    }
    public class LoglinesBookingDetailsDestination
    {
        public CodeDescriptionPair? DestinationPort { get; set; }
        public string? EstimatedDelivery { get; set; }
        public string? DeliveryRequiredBy { get; set; }
        public CodeDescriptionPair? DeliveryEquipmentNeeded { get; set; }
        public string? DeliveryPortTransportAdvised { get; set; }
        public string? ActualDelivery { get; set; }
    }

    public class LoglinesBookingDetailsShipmentDetails
    {
        public string? HouseBill { get; set; }
        public string? ShippersRef { get; set; }
        public string? TransportMode { get; set; }
        public string? TransportModeCode { get; set; }
        public string? ContainerMode { get; set; }
        public string? ContainerModeCode { get; set; }
        public string? GoodsDescription { get; set; }
        public string? MarksAndNumbers { get; set; }
        public string? ServiceLevelCode { get; set; }
        public string? ServiceLevelDescription { get; set; }
        public long Packs { get; set; }
        public string? OuterPacksUnitCode { get; set; }
        public string? OuterPacksUnitDescription { get; set; }
        public string? WeightMeasure { get; set; }
        public string? WeightMeasureUnit { get; set; }
        public string? VolumeMeasure { get; set; }
        public string? VolumeMeasureUnit { get; set; }
        public decimal ChargeableWeightVolume { get; set; }
    }

    public class LoglinesBookingDetailsCharges
    {
        public CodeDescriptionPair? IncoTerm { get; set; }
        public decimal? GoodsValue { get; set; }
        public string? GoodsValueCurrency { get; set; }
        public string? GoodsValueCurrencyDescription { get; set; }
        public string? AdditionalTerms { get; set; }
        public decimal? InsuranceValue { get; set; }
        public string? InsuranceValueCurrencyCode { get; set; }
        public string? InsuranceValueCurrencyDescription { get; set; }
        public CodeDescriptionPair? ChargeApply { get; set; }
    }
    public class LoglinesBookingDetailsContainers
    {
        public int ContainerCount { get; set; }
        public string? ContainerTypeCode { get; set; }
        public string? ContainerTypeDescription { get; set; }
        public string? ContainerNumber { get; set; }
        public string? TextSpotRateAutoratingMode { get; set; }
    }

    public class LoglinesBookingDetailsPacklines
    {
        public long Packs { get; set; }
        public Measure? WeightMeasure { get; set; }
        public string? GoodsDescription { get; set; }
        public string? LengthMeasure { get; set; }
        public string? WidthMeasure { get; set; }
        public string? HeightMeasure { get; set; }
        public Measure? UnitDimension { get; set; }
        public Measure? VolumeMeasure { get; set; }
        public decimal? NumericLinePrice { get; set; }
        public Currency? PriceLineCurrency { get; set; }
        public string? MarksAndNumbers { get; set; }
        public string? HarmonisedCode { get; set; }
        public string? PackageTypeCode { get; set; }
        public string? PackageTypeDescription { get; set; }

    }
    public class LoglinesBookingCreate
    {
        public string? DraftNo { get; set; }
        public string? EstimatedDelivery { get; set; }
        public string? EstimatedPickup { get; set; }
        public string? ReleaseTypeCode { get; set; }
        public string? ReleaseTypeDesc { get; set; }
        public string? OnBoardCode { get; set; }
        public string? OnboardDesc { get; set; }
        public string? SpecialInstruction { get; set; }
        public string? SpecialInstructionCode { get; set; }
        public string? TransportModeCode { get; set; }
        public string? TransportModeDesc { get; set; }
        public string? ContainerMode { get; set; }
        public string? ContainerModeCode { get; set; }
        public string? OriginPortCode { get; set; }
        public string? OriginPortName { get; set; }
        public string? DestinationPortCode { get; set; }
        public string? DestinationPortName { get; set; }
        public string? PickupRequiredBy { get; set; }
        public string? DeliveryRequiredBy { get; set; }
        public string? PickupEquipmentNeededCode { get; set; }
        public string? PickupEquipmentNeededDescription { get; set; }
        public string? DeliveryEquipmentNeededCode { get; set; }
        public string? DeliveryEquipmentNeededDescription { get; set; }
        public string? ChargesApplyCode { get; set; }
        public string? ChargesApplyDescription { get; set; }
        public IEnumerable<LoglinesBookingAddress> ShipperAddress { get; set; }
        public IEnumerable<LoglinesBookingAddress> ConsigneeAddress { get; set; }
        public LoglinesBookingCreateBookingDetails? LoglinesBookingCreateBookingDetails { get; set; }
        public IEnumerable<LoglinesBookingCreatePacklines>? loglinesBookingCreatePacklines { get; set; }
        public IEnumerable<LoglinesBookingContainerCollection>? loglinesContainerCollection { get; set; }

    }

    public class LoglinesBookingContainerCollection
    {
        public int ContainerCount { get; set; }
        public ContainerContainerType ContainerType { get; set; }
        public string? ContainerNumber { get; set; }
    }

    public class LoglinesBookingAddress
    {
        public string Company { get; set; }
        public string Address1 { get; set; }
        public string? Address2 { get; set; }
        public string AddressType { get; set; }
        public string? City { get; set; }
        public OrganizationAddressState? State { get; set; }
        public string? PostCode { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
        public string? ContactName { get; set; }
        public string? ContactPhoneNumber { get; set; }
        public string? ContactMobileNumber { get; set; }
        public string? ContactEmailAddress { get; set; }
    }
    
    public class LoglinesBookingCreateBookingDetails
    {
        public string? ShippersRef { get; set; }
        public string? ServiceLevelCode { get; set; }
        public string? ServiceLevelDescription { get; set; }
        public string? IncoTermCode { get; set; }
        public string? IncoTermDescription { get; set; }
        public string? AdditionalTerms { get; set; }
        public string? GoodsDescription { get; set; }
        public string? MarksAndNumbers { get; set; }
        public decimal GoodsValue { get; set; }
        public string? GoodsValueCurrencyCode { get; set; }
        public string? GoodsValueCurrencyDescription { get; set; }
        public decimal InsuranceValue { get; set; }
        public string? InsuranceValueCurrencyCode { get; set; }
        public string? InsuranceValueCurrencyDescription { get; set; }
        public int Packs { get; set; }
        public string? OuterPacksUnitCode { get; set; }
        public string? OuterPacksUnitDescription { get; set; }
        public decimal VolumeMeasure { get; set; }
        public string? VolumeMeasureUnitCode { get; set; }
        public string? VolumeMeasureUnitDescription { get; set; }
        public decimal WeightMeasure { get; set; }
        public string? WeightMeasureUnitCode { get; set; }
        public string? WeightMeasureUnitDescription { get; set; }

    }
    public class LoglinesBookingCreatePacklines
    {
        public long Packs { get; set; }
        public string? PackageTypeCode { get; set; }
        public string? PackageTypeDescription { get; set; }
        public decimal LengthMeasure { get; set; }
        public string? LengthMeasureUnitCode { get; set; }
        public string? LengthMeasureUnitDescription { get; set; }
        public decimal WidthMeasure { get; set; }
        public decimal HeightMeasure { get; set; }
        public decimal WeightMeasure { get; set; }
        public string? WeightMeasureUnitCode { get; set; }
        public string? WeightMeasureUnitDescription { get; set; }
        public decimal VolumeMeasure { get; set; }
        public string? VolumeMeasureUnitCode { get; set; }
        public string? VolumeMeasureUnitDescription { get; set; }
        public string? GoodsDescription { get; set; }
        public bool RequiresTemperatureControl { get; set; }
        public string? DatesLastKnownTransitWarehouseStatusDateTime { get; set; }
        public decimal MeasurementOutturnHeightMeasure { get; set; }
        public decimal MeasurementOutturnLengthMeasure { get; set; }
        public decimal MeasurementOutturnVolumeMeasure { get; set; }
        public decimal MeasurementOutturnWeightMeasure { get; set; }
        public decimal MeasurementOutturnWidthMeasure { get; set; }
        public int NumericDamagedPackages { get; set; }
        public short NumericEndPackNumber { get; set; }
        public short NumericItemNo { get; set; }
        public decimal NumericLinePrice { get; set; }
        public Currency PriceLineCurrency { get; set; }
        public decimal NumericLoadMet { get; set; }
        public int NumericOutturnedPackages { get; set; }
        public int NumericPackingOrder { get; set; }
        public int NumericPillagedPackages { get; set; }
        public decimal NumericRequiredTemperatureMaximum { get; set; }
        public decimal NumericRequiredTemperatureMinimum { get; set; }
        public string? TextExportReferenceNumber { get; set; }
        public string? TextHarmonizedCode { get; set; }
        public string? TextImportReferenceNumber { get; set; }
        public string? TextOutturnComment { get; set; }
        public string? TextPackLineId { get; set; }
        public string? TextReferenceNumber { get; set; }
        public string? MarksAndNumbers { get; set; }
        public string? HarmonisedCode { get; set; }
    }


    public class LoglinesBookingCreateDropdown
    {
        public List<ItemMode> PickupEquipmentNeeded { get; set; }
        public List<ItemMode> DeliveryEquipmentNeeded { get; set; }
        public List<ItemMode> TransportMode { get; set; }
        public List<ItemMode> ServiceLevel { get; set; }
        public List<ItemMode> PacksUnit { get; set; }
        public List<ItemMode> ChargesApply { get; set; }
        public List<ItemMode> WeightMeasure { get; set; }
        public List<ItemMode> VolumeMeasure { get; set; }
        public List<ItemMode> LengthWidthHeightMeasure { get; set; }
        public List<ItemMode> INCOterm { get; set; }
    }

    public class ItemMode
    {
        public string? Item { get; set; }
        public string? Value { get; set; }
        public List<string> Modes { get; set; }
    }

    public class Measure
    {
        public string Qty { get; set; }
        public string UnitCode { get; set; }
        public string UnitDescription { get; set; }
    }
}

