using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos.LastMilestone;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Models
{
    public class VendorBooking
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
        public string? SubmitedDate { get; set; }

    }

    public class TestEmailRequest
    {
        public string TestEmail { get; set; }
    }

    public class VendorBookingDetails
    {
        public VendorBookingDetailsOrigin DetailsOrigin { get; set; }
        public VendorBookingDetailsDestination DetailsDestination { get; set; }
        public VendorBookingDetailsLoading DetailsLoading { get; set; }
        public VendorBookingDetailsDischarge DetailsDischarge { get; set; }
        public IEnumerable<VendorBookingDetailsShipmentDetails> ShipmentDetails { get; set; }
        public VendorBookingDetailsCharges DetailsCharges { get; set; }
        public VendorBookingDetailsRelatedParties RelatedParties { get; set; }
        public IEnumerable<VendorBookingDetailsContainers> DetailsContainers { get; set; }
        public IEnumerable<VendorBookingDetailsPacklines> DetailsPacklines { get; set; }
        public IEnumerable<LoglinesMilestoneDto> Milestones { get; set; }
        public VendorField VendorField { get; set; }

    }
    public class VendorBookingDetailsRelatedParties
    {
        public VendorBookingAddress ConsignorPickupAddress { get; set; }
        public VendorBookingAddress ConsignorDocumentaryAddress { get; set; }
        public VendorBookingAddress ConsigneePickupAddress { get; set; }
        public VendorBookingAddress ConsigneeDocumentaryAddress { get; set; }
        public VendorBookingAddress NotifyPartiesAddress { get; set; }
    }

    public class VendorBookingDetailsOrigin
    {
        public CodeDescriptionPair? OriginPort { get; set; }
        public string? EstimatedPickup { get; set; }
        public string? PickupRequiredBy { get; set; }
        public CodeDescriptionPair? PickupEquipmentNeeded { get; set; }
        public string? PortTransportAdvised { get; set; }
        public string? ActualPickup { get; set; }
    }
    public class VendorBookingDetailsDestination
    {
        public CodeDescriptionPair? DestinationPort { get; set; }
        public string? EstimatedDelivery { get; set; }
        public string? DeliveryRequiredBy { get; set; }
        public CodeDescriptionPair? DeliveryEquipmentNeeded { get; set; }
        public string? DeliveryPortTransportAdvised { get; set; }
        public string? ActualDelivery { get; set; }
    }
    public class VendorBookingDetailsLoading
    {
        public CodeDescriptionPair? LoadingPort { get; set; }
        public string? EstimatedLoading { get; set; }
        public string? LoadingRequiredBy { get; set; }
        public CodeDescriptionPair? LoadingEquipmentNeeded { get; set; }
        public string? LoadingPortTransportAdvised { get; set; }
        public string? ActualLoading { get; set; }
    }

    public class VendorBookingDetailsDischarge
    {
        public CodeDescriptionPair? DischargePort { get; set; }
        public string? EstimatedDischarge { get; set; }
        public string? DischargeRequiredBy { get; set; }
        public CodeDescriptionPair? DischargeEquipmentNeeded { get; set; }
        public string? DischargePortTransportAdvised { get; set; }
        public string? ActualDischarge { get; set; }
    }

    public class VendorBookingDetailsShipmentDetails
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
    }

    public class VendorBookingDetailsCharges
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
    public class VendorBookingDetailsContainers
    {
        public int ContainerCount { get; set; }
        public string? ContainerTypeCode { get; set; }
        public string? ContainerTypeDescription { get; set; }
        public string? ContainerNumber { get; set; }
        public string? TextSpotRateAutoratingMode { get; set; }
    }

    public class VendorBookingDetailsPacklines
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
    public class VendorBookingCreate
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
        public string? PortOfLoadingCode { get; set; }
        public string? PortOfLoadingName { get; set; }
        public string? PortOfDischargeCode { get; set; }
        public string? PortOfDischargeName { get; set; }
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
        public string? VendorEmail { get; set; }
        public string? VendorName { get; set; }
        public List<string>? OrderReferences { get; set; }
        public string? BookingReference {  get; set; }
      
        public string? EmailByBranch { get; set; }
        public bool WoodenPackage { get; set; }
        public string? DangerousGoods { get; set; }
        public bool Battery { get; set; }
        public bool isEdit { get; set; } = false;
        public string? EditDesc { get; set; }
        public string? BranchCode { get; set; }

        public IEnumerable<VendorBookingAddress> ShipperAddress { get; set; }
        public IEnumerable<VendorBookingAddress> ConsigneeAddress { get; set; }
        public IEnumerable<VendorBookingAddress> NotifyPartiesAddress { get; set; }
        public VendorBookingCreateBookingDetails? VendorBookingCreateBookingDetails { get; set; }
        public IEnumerable<VendorBookingCreatePacklines>? vendorBookingCreatePacklines { get; set; }
        public IEnumerable<VendorBookingContainerCollection>? vendorContainerCollection { get; set; }
    }

    public class VendorBookingContainerCollection
    {
        public int ContainerCount { get; set; }
        public string? SealNumber { get; set; }
        public ContainerContainerType ContainerType { get; set; }
        public string? ContainerNumber { get; set; }
    }

    public class VendorBookingAddress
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

    public class VendorBookingCreateBookingDetails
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
        public string? BranchCode { get; set; }
        public string? PortOfLoading { get; set; }
        public bool WoodenPackage { get; set; } = false;
        public object? DangerousGoods { get; set; }
        public bool Battery { get; set; } = false;

    }
    public class VendorBookingCreatePacklines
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
        public CargowiseLibrary.UniversalShipment.Commodity? Commodity { get; set; }
    }


    public class VendorBookingCreateDropdown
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
        public List<ItemMode> PaymentTerm { get; set; }
        public List<ItemMode> Commodity { get; set; }

    }

    public class VendorItemMode
    {
        public string? Item { get; set; }
        public string? Value { get; set; }
        public List<string> Modes { get; set; }
    }

    public class VendorMeasure
    {
        public string Qty { get; set; }
        public string UnitCode { get; set; }
        public string UnitDescription { get; set; }
    }
    public class CopyVendorBookingRequest
    {
        public string? NewVendorEmail { get; set; }
        public string? NewVendorName { get; set; }
        public string? NewEmailByBranch { get; set; }
        public string? NewEstimatedDelivery { get; set; }
        public string? NewEstimatedPickup { get; set; }
        public string? NewPickupRequiredBy { get; set; }
        public string? NewDeliveryRequiredBy { get; set; }
    }
}
