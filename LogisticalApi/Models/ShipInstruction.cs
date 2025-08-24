using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos.LastMilestone;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Models.CargowiseData;
using System.Text.Json.Serialization;

namespace LogisticalApi.Models
{
    public class ShipInstruction
    {

        public string BookingNo { get; set; }
        public string Status { get; set; }
        public string? ConsignorName { get; set; }
        public string? ConsigneeName { get; set; }
        public string? NotifyParties { get; set; }
        public string? GoodsDescription { get; set; }
        public string? OriginPort { get; set; }
        public string? DestinationPort { get; set; }
        public int Packs { get; set; }
        public string? VolumeMeasureM3 { get; set; }
        public string? ShippersRef { get; set; }
        public string? WeightMeasureKG { get; set; }
        public string? MasterBill { get; set; }
        public string? LoadPortArrivalConsol { get; set; }
        public string? DischargePortArrivalConsol { get; set; }
        public string TransportModeCode { get; set; }
        public string TransportModeDescription { get; set; }
        public string? ETDArrivalConsol { get; set; }
        public string? ETDInternationalArrivalConsol { get; set; }
        public string? SystemLastEdit { get; set; }
        public bool FlagsCanceledStatus { get; set; }
        public bool FlagsDirect { get; set; }
        public string? DatesIssueDate { get; set; }
    }

    public class ShipInstructionDetails
    {
        public string ShipInstructionNo { get; set; }
        public ShipInstructionDetailsOrigin DetailsOrigin { get; set; }
        public ShipInstructionDetailsDestination DetailsDestination { get; set; }
        public ShipInstructionDetailsLoading DetailsLoading { get; set; }
        public ShipInstructionDetailsDischarge DetailsDischarge { get; set; }
        public IEnumerable<ShipInstructionDetailsShipmentDetails> ShipmentDetails { get; set; }
        public ShipInstructionDetailsCharges DetailsCharges { get; set; }
        public ShipInstructionDetailsRelatedParties RelatedParties { get; set; }
        public IEnumerable<ShipInstructionDetailsContainers> DetailsContainers { get; set; }
        public IEnumerable<ShipInstructionDetailsPacklines> DetailsPacklines { get; set; }
        public IEnumerable<LoglinesMilestoneDto> Milestones { get; set; }
        public VendorField VendorField { get; set; }

    }
    public class ShipInstructionDetailsRelatedParties
    {
        public ShipInstructionAddress ConsignorPickupAddress { get; set; }
        public ShipInstructionAddress ConsignorDocumentaryAddress { get; set; }
        public ShipInstructionAddress ConsigneePickupAddress { get; set; }
        public ShipInstructionAddress ConsigneeDocumentaryAddress { get; set; }
        public ShipInstructionAddress NotifyPartiesAddress { get; set; }
    }

    public class ShipInstructionDetailsOrigin
    {
        public CodeDescriptionPair? OriginPort { get; set; }
        public string? EstimatedPickup { get; set; }
        public string? PickupRequiredBy { get; set; }
        public CodeDescriptionPair? PickupEquipmentNeeded { get; set; }
        public string? PortTransportAdvised { get; set; }
        public string? ActualPickup { get; set; }
    }
    public class ShipInstructionDetailsDestination
    {
        public CodeDescriptionPair? DestinationPort { get; set; }
        public string? EstimatedDelivery { get; set; }
        public string? DeliveryRequiredBy { get; set; }
        public CodeDescriptionPair? DeliveryEquipmentNeeded { get; set; }
        public string? DeliveryPortTransportAdvised { get; set; }
        public string? ActualDelivery { get; set; }
    }

    public class ShipInstructionDetailsLoading
    {
        public CodeDescriptionPair? LoadingPort { get; set; }
        public string? EstimatedLoading { get; set; }
        public string? LoadingRequiredBy { get; set; }
        public CodeDescriptionPair? LoadingEquipmentNeeded { get; set; }
        public string? LoadingPortTransportAdvised { get; set; }
        public string? ActualLoading { get; set; }
    }

    public class ShipInstructionDetailsDischarge
    {
        public CodeDescriptionPair? DischargePort { get; set; }
        public string? EstimatedDischarge { get; set; }
        public string? DischargeRequiredBy { get; set; }
        public CodeDescriptionPair? DischargeEquipmentNeeded { get; set; }
        public string? DischargePortTransportAdvised { get; set; }
        public string? ActualDischarge { get; set; }
    }
    public class ShipInstructionDetailsShipmentDetails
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
        public decimal? ChargeableMeasure { get; set; }
        public string? SubmitedDate { get; set; }
        public List<string>? OrderReferences { get; set; }
        public string? VendorName { get; set; }

    }

    public class ShipInstructionDetailsCharges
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
    public class ShipInstructionDetailsContainers
    {
        public int ContainerCount { get; set; }
        public string? ContainerTypeCode { get; set; }
        public string? ContainerTypeDescription { get; set; }
        public string? ContainerNumber { get; set; }
        public string? SealNumber { get; set; }
        public string? TextSpotRateAutoratingMode { get; set; }
    }

    public class ShipInstructionDetailsPacklines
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
        public Commodity? Commodity { get; set; }
    }
    public class ShipInstructionCreate
    {
        public string? BookingNo { get; set; }
        [JsonIgnore]
        public string? EstimatedDelivery { get; set; }
        [JsonIgnore]
        public string? EstimatedPickup { get; set; }
        [JsonIgnore]
        public string? ReleaseTypeCode { get; set; }
        [JsonIgnore]
        public string? ReleaseTypeDesc { get; set; }
        [JsonIgnore]
        public string? OnBoardCode { get; set; }
        [JsonIgnore]
        public string? OnboardDesc { get; set; }
        [JsonIgnore]
        public string? SpecialInstruction { get; set; }
        [JsonIgnore]
        public string? SpecialInstructionCode { get; set; }
        [JsonIgnore]
        public string? TransportModeCode { get; set; }
        [JsonIgnore]
        public string? TransportModeDesc { get; set; }
        [JsonIgnore]
        public string? ContainerMode { get; set; }
        [JsonIgnore]
        public string? ContainerModeCode { get; set; }
        [JsonIgnore]
        public string? OriginPortCode { get; set; }
        [JsonIgnore]
        public string? OriginPortName { get; set; }
        public string? PortOfLoadingCode { get; set; }
        public string? PortOfLoadingName { get; set; }
        public string? PortOfDischargeCode { get; set; }
        public string? PortOfDischargeName { get; set; }
        [JsonIgnore]
        public string? DestinationPortCode { get; set; }
        [JsonIgnore]
        public string? DestinationPortName { get; set; }
        [JsonIgnore]
        public string? PickupRequiredBy { get; set; }
        [JsonIgnore]
        public string? DeliveryRequiredBy { get; set; }
        [JsonIgnore]
        public string? PickupEquipmentNeededCode { get; set; }
        [JsonIgnore]
        public string? PickupEquipmentNeededDescription { get; set; }
        [JsonIgnore]
        public string? DeliveryEquipmentNeededCode { get; set; }
        [JsonIgnore]
        public string? DeliveryEquipmentNeededDescription { get; set; }
        [JsonIgnore]
        public string? ChargesApplyCode { get; set; }
        [JsonIgnore]
        public string? ChargesApplyDescription { get; set; }
        [JsonIgnore]
        public string? VendorEmail { get; set; }
        public string? VendorName { get; set; }
        public List<string>? OrderReferences { get; set; }
        [JsonIgnore]
        public string? BookingReference { get; set; }
        public string? EmailByBranch { get; set; }
        [JsonIgnore]
        public bool WoodenPackage { get; set; }
        [JsonIgnore]
        public string? DangerousGoods { get; set; }
        [JsonIgnore]
        public bool Battery { get; set; }
        [JsonIgnore]
        public bool isEdit { get; set; } = false;
        [JsonIgnore]
        public string? EditDesc { get; set; }
        [JsonIgnore]
        public string? BranchCode { get; set; }
        [JsonIgnore]
        public IEnumerable<ShipInstructionAddress>? ShipperAddress { get; set; }
        [JsonIgnore]
        public IEnumerable<ShipInstructionAddress>? ConsigneeAddress { get; set; }
        [JsonIgnore]
        public IEnumerable<ShipInstructionAddress>? NotifyPartiesAddress { get; set; }

        public ShipInstructionCreateBookingDetails? ShipInstructionCreateBookingDetails { get; set; }
        public IEnumerable<ShipInstructionCreatePacklines>? shipInstructionCreatePacklines { get; set; }
        public IEnumerable<ShipInstructionContainerCollection>? shipInstructionContainerCollection { get; set; }
    }

    public class ShipInstructionContainerCollection
    {
        public int ContainerCount { get; set; }
        public string? SealNumber { get; set; }
        public ContainerContainerType ContainerType { get; set; }
        public string? ContainerNumber { get; set; }
    }

    public class ShipInstructionAddress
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
        public string? EoriNumber { get; set; }
        public UNLOCO? Unloco { get; set; }
    }

    public class ShipInstructionCreateBookingDetails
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
        public decimal? ChargeableMeasure { get; set; }
        [JsonIgnore]
        public string? BranchCode { get; set; }
        [JsonIgnore]
        public bool WoodenPackage { get; set; } = false;
        [JsonIgnore]
        public object? DangerousGoods { get; set; }
        [JsonIgnore]
        public bool Battery { get; set; } = false;
    }
    public class ShipInstructionCreatePacklines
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
        public string? TextImportReferenceNumber { get; set; }
        public string? TextOutturnComment { get; set; }
        public string? TextPackLineId { get; set; }
        public string? TextReferenceNumber { get; set; }
        public string? MarksAndNumbers { get; set; }
        public string? HarmonisedCode { get; set; }
        public CargowiseLibrary.UniversalShipment.Commodity? Commodity { get; set; }
    }


    public class ShipInstructionCreateDropdown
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
        public List<ItemMode> WoodenPackage { get; set; }
        public List<ItemMode> DangerousGoods { get; set; }
        public List<ItemMode> Battery { get; set; }

    }

    public class ShipInstructionItemMode
    {
        public string? Item { get; set; }
        public string? Value { get; set; }
        public List<string> Modes { get; set; }
    }

    public class ShipInstructionMeasure
    {
        public string Qty { get; set; }
        public string UnitCode { get; set; }
        public string UnitDescription { get; set; }
    }
}
