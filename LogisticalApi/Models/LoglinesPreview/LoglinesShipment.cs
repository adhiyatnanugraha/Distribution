using System.Text.Json.Serialization;
using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos.LastMilestone;

namespace LogisticalApi.Models
{
    public class LoglinesShipment
    {
        public string ShipmentID { get; set; }
        public string ShipperRef { get; set; }
        public string Exception { get; set; }
        public string ActualDate { get; set; }
        public string EventCode { get; set; }
        public string EventDescription { get; set; }
        public string Status { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MilestoneDateType MilestoneDateType {get; set;}
        public string ConsignorName { get; set; }
        public string TextConsignee { get; set; }
        public string OriginPortCode { get; set; }
        public string OriginPortName { get; set; }
        public string DatesETDShipment { get; set; }
        public string DestinationPortCode { get; set; }
        public string DestinationPortName { get; set; }
        public string DatesETAShipment { get; set; }
        public int NumericTotalNumberOfOuterPacks { get; set; }
        public string TextOuterPacksUnitCode { get; set; }
        public string TextOuterPacksUnitDesc { get; set; }
        public decimal WeightMeasure { get; set; }
        public string WeightUnitCode { get; set; }
        public string WeightUnitDesc { get; set; }
        public decimal VolumeMeasure { get; set; }
        public string VolumeUnitCode { get; set; }
        public string VolumeUnitDesc { get; set; }
        public string TextOrderReferences { get; set; }
        public string ETDArrivalConsol { get; set; }
        public string ETDInternationalArrivalConsol { get; set; }
        public string ETAArrivalConsol { get; set; }
        public string ETAInternationalArrivalConsol { get; set; }
        public int Packs { get; set; }
        public string GoodsDescription { get; set; }
        public string LoadPortCodeArrivalConsol { get; set; }
        public string LoadPortArrivalConsol { get; set; }
        public string DischargePortCodeArrivalConsol { get; set; }
        public string DischargePortArrivalConsol { get; set; }
        public string VoyageFlightTruckJourney { get; set; }
        public string TransportModeCode { get; set; }
        public string TransportModeDescription { get; set; }
        public bool FlagBooking { get; set; }
        public bool FlagCanceledStatus { get; set; }
        public bool FlagDirect { get; set; }
        public bool FlagIsCFSRegistered { get; set; }
        public bool FlagIsHighRisk { get; set; }
        public bool FlagIsNeutralMaster { get; set; }
        public bool FlagIsShipping { get; set; }
        public bool FlagIsSplitShipment { get; set; }
        public string DatesBookedDate { get; set; }
        public string DatesExportReceivingDepotDispatchRequested { get; set; }
        public string DatesExportReceivingDepotReceiptRequested { get; set; }
        public string DatesImportReleaseDepotDispatchRequested { get; set; }
        public string DatesImportReleaseDepotReceiptRequested { get; set; }
        public string DatesIssueDate { get; set; }
        public string DatesOnBoardDate { get; set; }
        public int NumericCopyBills { get; set; }
        public decimal NumericGoodsValue { get; set; }
        public decimal NumericInsuranceValue { get; set; }
        public int NumericOriginalBills { get; set; }
        public int NumericPackingOrder { get; set; }
        public decimal NumericShipperCODAmount { get; set; }
        public decimal TextChargesApply { get; set; }
        public string TextConsigneeDeliveryAddress { get; set; }
        public string TextConsignor { get; set; }
        public string TextConsignorPickupAddress { get; set; }
        public string TextContainerMode { get; set; }
        public string TextGoodsValueCurrency { get; set; }
        public string TextINCOTerm { get; set; }
        public string TextInsuranceValueCurrency { get; set; }
        public string TextServiceLevel { get; set; }
        public string TextShipmentType { get; set; }
        public string TextShippedOnBoardType { get; set; }
        public string TextShippingPaymentTerms { get; set; }
        public string TextTransportMode { get; set; }
        public string TextAutoratingMode1 { get; set; }
        public string TextAutoratingMode2 { get; set; }
        public string TextAutoratingMode3 { get; set; }
        public string TextCommunityTransitStatus { get; set; }
        public string TextConsigneeCode { get; set; }
        public string TextConsigneeName { get; set; }
        public string TextConsignorCode { get; set; }
        public string TextDomesticPaymentTerms { get; set; }
        public string TextHouseBill { get; set; }
        public string TextHouseBillType { get; set; }
        public string TextInterimReceipt { get; set; }
        public string TextOwnersRef { get; set; }
        public string TextPickupAddressCode { get; set; }
        public string TextPickupAddressName { get; set; }
        public string TextReleaseType { get; set; }
        public string TextScreening { get; set; }
        public string TextWarehouseLocation { get; set; }
        public LoglinesShipmentAction Actions { get; set; }
    }

    public class LoglinesShipmentDetails
    {
        public string HouseBill { get; set; }
        public string ShippersRef { get; set; }
        public string OrderRef { get; set; }
        public string TransportMode { get; set; }
        public string ContainerMode { get; set; }
        public string ServiceLevelCode { get; set; }
        public string ServiceLevelDescription { get; set; }
        public string GoodsDescription { get; set; }
        public int Packs { get; set; }
        public string OuterPacksUnitCode { get; set; }
        public string OuterPacksUnitDescription { get; set; }
        public decimal TotalWeight { get; set; }
        public string TotalWeightUnit { get; set; }
        public decimal TotalVolume { get; set; }
        public string TotalVolumeUnit { get; set; }
        //public decimal ChargeableWeightOrVolume { get; set; }
        public LoglinesShipmentCharges Charges { get; set; }
        public LoglinesShipmentOrigin Origin { get; set; }
        public LoglinesShipmentDestination Destination { get; set; }
        public LoglinesShipmentDetailsNotes Notes { get; set; }
        public LoglinesShipmentAddress ConsignorPickupAddress { get; set; }
        public LoglinesShipmentAddress ConsigneePickupAddress { get; set; }
        public LoglinesShipmentAddress ConsignorDocumentaryAddress { get; set; }
        public LoglinesShipmentAddress ConsigneeDocumentaryAddress { get; set; }

        public IEnumerable<LoglinesMilestoneDto> Milestones { get; set; } //list
        public IEnumerable<LoglinesShipmentPackLines> PackLines { get; set; } //list
        public IEnumerable<LoglinesShipmentOrders> Orders { get; set; } //list
        public IEnumerable<LoglinesShipmentRelatedInvoices> RelatedInvoices { get; set; } //list
        public IEnumerable<LoglinesShipmentTracking> ShipmentTracking { get; set; } //list

    }

    public class LoglinesShipmentDetailsNotes
    {
        public string SpecialInstructions { get; set; }
        public string DetailedGoodsDesc { get; set; }
        public string MarksAndNumbers { get; set; }
       
    }

    public class LoglinesShipmentAddress
    {
        public string Company { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public OrganizationAddressState State { get; set; }
        public string PostCode { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
        public string ContactName { get; set; }
        public string ContactPhoneNumber { get; set; }
        public string ContactMobileNumber { get; set; }
        public string ContactEmailAddress { get; set; }
    }

    

    public class LoglinesShipmentCharges
    {
        public string INCOTerm { get; set; }
        public decimal GoodsValue { get; set; }
        public string GoodsValueCurrencyCode { get; set; }
        public string GoodsValueCurrencyDescription { get; set; }
        public string AdditionalTerms { get; set; }
        public decimal InsuranceValue { get; set; }
        public string InsuranceValueCurrencyCode { get; set; }
        public string InsuranceValueCurrencyDescription { get; set; }
        public string ChargesApply { get; set; }
    }

    public class LoglinesShipmentOrigin
    {
        public string? PortName { get; set; }
        public string ETDShipment { get; set; }
        public string EstimatedPickup { get; set; }
        public string PicRequiredBy { get; set; }
        public string PickupTrnAdvised { get; set; }
        public string ActualPickup { get; set; }
    }
    public class LoglinesShipmentDestination
    {
        public string PortName { get; set; }
        public string ETAShipment { get; set; }
        public string EstimatedDelivery { get; set; }
        public string DlvRequiredBy { get; set; }
        public string DeliveryPortTransportAdvised { get; set; }
        public string DeliveryDate { get; set; }
    }

    public class LoglinesShipmentPackLines
    {
        public string OrderNumber { get; set; }
        public long PackedQuantity { get; set; }
        public string PackTypeCode { get; set; }
        public string PackTypeDesc { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string UDCode { get; set; }
        public string UDDesc { get; set; }
        public decimal Weight { get; set; }
        public string UQWeightCode { get; set; }
        public string UQWeightDesc { get; set; }
        public decimal Volume { get; set; }
        public string UQVolumeCode { get; set; }
        public string UQVolumeDesc { get; set; }
        public string Description { get; set; }
        public string MarksAndNumbers { get; set; }
        public decimal LinePrice { get; set; }
        public Currency Currency { get; set; }
        public string TariffNo { get; set; }
        public string ContainerNo { get; set; }
    }

    public class LoglinesShipmentOrders
    {
        public string OrderNo { get; set; }
        public byte SplitNumber { get; set; }
        public string TransportMode { get; set; }
        public string Supplier { get; set; }
        public string Buyer { get; set; }
        public string Status { get; set; }
        public string OrderDate { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public int? PacksValue { get; set; }
        public string PacksCode { get; set; }
    }

    public class LoglinesShipmentTracking
    {
        public string ContainerNo { get; set; }
        public string ContainerType { get; set; }
        public string ContainerMode { get; set; }
        public string DeliveryMode { get; set; }
        public List<string> RelatedShipmentNumbers { get; set; } = new List<string>();
        public string ConsolNo { get; set; }
        public string SealNo { get; set; }
        public string VesselName { get; set; }
        public string VoyageNo { get; set; }
        public string EmptyReturnedOn { get; set; }
        public string ContainerETD { get; set; }
        public string ContainerETA { get; set; }
        public string PortOfLoadingCode { get; set; }
        public string PortOfLoadingDesc { get; set; }
        public string PortOfDischargeCode { get; set; }
        public string PortOfDischargeDesc { get; set; }
        public decimal Weight { get; set; }
        public string ContainerActualDeparture { get; set; }
        public string ContainerActualArrival { get; set; }
    }

    public class LoglinesShipmentRelatedInvoices
    {
        public string TransactionType { get; set; }
        public string Terms { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? FullyPaidDate { get; set; }
        public bool Canceled { get; set; }
        public string Ledger { get; set; }
        public double TransactionAmountInTransactionCurrency { get; set; }
        public string TransactionCurrency { get; set; }
        public string Description { get; set; }
        public string JobInvoiceNo { get; set; }
        public string JobNumber { get; set; }
        public string TransactionNumber { get; set; }

    }

    public class LoglinesShipmentAction
    {
        public string Container { get; set; }
        public bool Filters { get; set; }
        public bool NewBooking { get; set; }
        public bool ViewDetails { get; set; }
        public bool BookAgain { get; set; }
        public bool ViewRelatedEDocs { get; set; }
        public bool DownloadEDocs { get; set; }
        public bool ViewTrack { get; set; }
        public bool ViewEDocs { get; set; }
        public bool ViewMessages { get; set; }
        public bool ViewNotes { get; set; }
        public bool ViewDocuments { get; set; }
        public bool ViewMilestone { get; set; }
        public bool ViewEvent { get; set; }
        public bool ExportToExcel { get; set; }
        public bool ConfigureColumns { get; set; }
        public LoglinesShipmentActionContainer ActionContainer { get; set; }

    }

    public class LoglinesShipmentActionContainer
    {
        public string Container { get; set; }
        public string ContainerType { get; set; }
        public string ContainerMode { get; set; }
        public string ContainerID { get; set; }
        public double Weight { get; set; }
        public string Carrier { get; set; }
        public string Vessel { get; set; }
        public string VoyageFlightNoTruckRef { get; set; }
        public string GrossWeightVerificationMethod { get; set; }
        public DateTime? LastEditTime { get; set; }
        public string TrackingHistoryMilestone { get; set; }
    }
    
    public enum MilestoneDateType
    {
        Undefined,
        Actual,
        Estimated
    }
}
