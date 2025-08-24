namespace LogisticalApi.Models
{
    public class IFBShipment
    {
        public string ShipmentID { get; set; }
        public string GoodsDescription { get; set; }
        public string ShipperRef { get; set; }
        public string OriginPort { get; set; }
        public string DestinationPort { get; set; }
        public int Packs { get; set; }
        public string WeightMeasure { get; set; }
        public string WeightUnitCode { get; set; }
        public string VolumeMeasure { get; set; }
        public string VolumeUnitCode { get; set; }
        public string MasterBill { get; set; }
        public string LoadPortCodeArrivalConsol { get; set; }
        public string LoadPortArrivalConsol { get; set; }
        //public string LoadPortCodeInternationalArrivalConsol { get; set; }
        //public string LoadPortInternationalArrivalConsol { get; set; }
        public string DischargePortCodeArrivalConsol { get; set; }
        public string DischargePortArrivalConsol { get; set; }
        //public string DischargePortCodeInternationalArrivalConsol { get; set; }
        //public string DischargePortInternationalArrivalConsol { get; set; }
        public string ConsignorName { get; set; }
        public DateTime ETDArrivalConsol { get; set; }
        public DateTime ETDInternationalArrivalConsol { get; set; }
        public DateTime ETAArrivalConsol { get; set; }
        public DateTime ETAInternationalArrivalConsol { get; set; }
        public DateTime ActualTimeOfDeparture { get; set; }
        public string VoyageFlightTruckJourney { get; set; }
        public string CarrierArrivalConsol { get; set; }
        public string CarrierInternationalArrivalConsol { get; set; }
        public string ArrivalCTO { get; set; }
        public string InternationalArrivalCTO { get; set; }
        public string CTOAvailable { get; set; }
        public string ArrivalCFS { get; set; }
        public string InternationalArrivalCFS { get; set; }
        public string ShipmentCFSAvailable { get; set; }
        public int CountAll { get; set; }
        public int CountScannedAll { get; set; }
        public int CountCleared { get; set; }
        public int CountScannedCleared { get; set; }
        public int CountHeld { get; set; }
        public int CountScannedHeld { get; set; }
        public int CountNon { get; set; }
        public int CountScannedNon { get; set; }
        public int CountShortItem { get; set; }
        public int CountSurplusItem { get; set; }
        public string Carrier { get; set; }
        public string TransportModeCode { get; set; }
        public string TransportModeDescription { get; set; }
        public bool FlagBooking { get; set; }
        public bool FlagCanceledStatus { get; set; }
        public bool FlagConfirmed { get; set; }
        public bool FlagContactHasWebBookingViewRight { get; set; }
        public bool FlagContactHasWebCFSShipmentViewRight { get; set; }
        public bool FlagDirect { get; set; }
        public bool FlagGatePassRequired { get; set; }
        public bool FlagHasAttachedOrders { get; set; }
        public bool FlagIsCFSRegistered { get; set; }
        public bool FlagIsDomesticShipment { get; set; }
        public bool FlagIsHighRisk { get; set; }
        public bool FlagIsNeutralMaster { get; set; }
        public bool FlagIsShipping { get; set; }
        public bool FlagIsSplitShipment { get; set; }
        public bool FlagLegacySupportColumnsStart { get; set; }
        public bool FlagOverrideWaybillDefaults { get; set; }
        public bool FlagShipmentAndPacksPackageCountMatches { get; set; }
        public bool FlagShipmentAndPacksVolumeMatches { get; set; }
        public bool FlagShipmentAndPacksWeightMatches { get; set; }
        public DateTime DatesActualPickup { get; set; }
        public DateTime DatesBookedDate { get; set; }
        public DateTime DatesClientReqETA { get; set; }
        public DateTime DatesETADepartureConsol { get; set; }
        public DateTime DatesETAShipment { get; set; }
        public DateTime DatesETDDepartureConsol { get; set; }
        public DateTime DatesETDShipment { get; set; }
        public DateTime DatesExportReceivingDepotDispatchRequested { get; set; }
        public DateTime DatesExportReceivingDepotReceiptRequested { get; set; }
        public DateTime DatesImportReleaseDepotDispatchRequested { get; set; }
        public DateTime DatesImportReleaseDepotReceiptRequested { get; set; }
        public DateTime DatesInterimReceipt { get; set; }
        public DateTime DatesIssueDate { get; set; }
        public DateTime DatesOnBoardDate { get; set; }
        public DateTime DatesOutturnDate { get; set; }
        public DateTime DatesSystemCreateTimeUTC { get; set; }
        public DateTime DatesSystemLastEditTimeUTC { get; set; }
        public DateTime DatesUXMLUpdateCutOffDate { get; set; }
        public decimal MeasurementCarrierVolume { get; set; }
        public decimal MeasurementCarrierWeight { get; set; }
        public decimal MeasurementClientVolume { get; set; }
        public decimal MeasurementClientWeight { get; set; }
        public decimal MeasurementTotalVolumeOfOuterPacks { get; set; }
        public decimal MeasurementTotalWeightOfOuterPacks { get; set; }
        public decimal NumericCarrierChargeable { get; set; }
        public decimal NumericCarrierLoadingMeters { get; set; }
        public decimal NumericChargeableWeightVolume { get; set; }
        public decimal NumericClientChargeable { get; set; }
        public decimal NumericClientLoadingMeters { get; set; }
        public int NumericCopyBills { get; set; }
        public int NumericCountShortHeld { get; set; }
        public decimal NumericGatewaySell { get; set; }
        public decimal NumericGoodsValue { get; set; }
        public int NumericInners { get; set; }
        public decimal NumericInsuranceValue { get; set; }
        public decimal NumericLoadingMeters { get; set; }
        public int NumericMasterHouseUnderbondCount { get; set; }
        public decimal NumericNegotiatedCost { get; set; }
        public int NumericOrderCount { get; set; }
        public int NumericOriginalBills { get; set; }
        public decimal NumericPackingOrder { get; set; }
        public decimal NumericShipperCODAmount { get; set; }
        public decimal NumericSpotRate { get; set; }
        public int NumericTEUCount { get; set; }
        public int NumericTotalNumberOfOuterPacks { get; set; }
        public int NumericVisibleTabs { get; set; }
        public string TextChargesApply { get; set; }
        public string TextClient { get; set; }
        public string TextConsignee { get; set; }
        public string TextConsigneeDeliveryAddress { get; set; }
        public string TextConsignor { get; set; }
        public string TextConsignorPickupAddress { get; set; }
        public string TextContainerMode { get; set; }
        public string TextCreatedByStaff { get; set; }
        public string TextCurrency { get; set; }
        public string TextDeliveryAgent { get; set; }
        public string TextDeliveryCFSAddress { get; set; }
        public string TextDestinationCountryRegion { get; set; }
        public string TextDischargePort { get; set; }
        public string TextExportBroker { get; set; }
        public string TextFreightRateDestination { get; set; }
        public string TextFreightRateOrigin { get; set; }
        public string TextGoodsValueCurrency { get; set; }
        public string TextHouseBillPlaceOfIssue { get; set; }
        public string TextImportBroker { get; set; }
        public string TextINCOTerm { get; set; }
        public string TextInnerPacksUnit { get; set; }
        public string TextInsuranceValueCurrency { get; set; }
        public string TextLastEditedByStaff { get; set; }
        public string TextLoadPort { get; set; }
        public string TextLocation { get; set; }
        public string TextMasterLead { get; set; }
        public string TextOriginCountryRegion { get; set; }
        public string TextOuterPacksUnit { get; set; }
        public string TextPickupCFSAddress { get; set; }
        public string TextPlaceOfDischarge { get; set; }
        public string TextPlaceOfReceipt { get; set; }
        public string TextSailingExport { get; set; }
        public string TextServiceLevel { get; set; }
        public string TextShipmentType { get; set; }
        public string TextShippedOnBoardType { get; set; }
        public string TextShippingPaymentTerms { get; set; }
        public string TextSplitSwitchShipment { get; set; }
        public string TextStatus { get; set; }
        public string TextTranshipmentAgent { get; set; }
        public string TextTransportMode { get; set; }
        public string TextAdditionalTerms { get; set; }
        public string TextAutoratingMode1 { get; set; }
        public string TextAutoratingMode2 { get; set; }
        public string TextAutoratingMode3 { get; set; }
        public string TextBookingCode { get; set; }
        public string TextBookingName { get; set; }
        public string TextCarrierServiceLevel { get; set; }
        public string TextCFSReference { get; set; }
        public string TextClearCount { get; set; }
        public string TextCODType { get; set; }
        public string TextCode { get; set; }
        public string TextCommunityTransitStatus { get; set; }
        public string TextConsigneeCode { get; set; }
        public string TextConsigneeName { get; set; }
        public string TextConsignorCode { get; set; }
        public string TextConsignorShipperName { get; set; }
        public string TextConsolRef { get; set; }
        public string TextContainerNumbers { get; set; }
        public string TextControllingCustomerCode { get; set; }
        public string TextControllingCustomerName { get; set; }
        public string TextDeliveryAddressCode { get; set; }
        public string TextDeliveryAddressName { get; set; }
        public string TextDeliveryCFSCode { get; set; }
        public string TextDeliveryCFSName { get; set; }
        public string TextDomesticPaymentTerms { get; set; }
        public string TextEFreightStatus { get; set; }
        public string TextFreightLabelURL { get; set; }
        public string TextHBLDeliveryMode { get; set; }
        public string TextHeldCount { get; set; }
        public string TextHouseBill { get; set; }
        public string TextHouseBillType { get; set; }
        public string TextHouseBillURL { get; set; }
        public string TextInterimReceipt { get; set; }
        public string TextItemCount { get; set; }
        public string TextLastLoginOrganization { get; set; }
        public string TextMarksAndNumbers { get; set; }
        public string TextMilestonesTextSummary { get; set; }
        public string TextNotifyParty1 { get; set; }
        public string TextNotifyParty2 { get; set; }
        public string TextNotifyParty3 { get; set; }
        public string TextOrderReferences { get; set; }
        public string TextOwnersRef { get; set; }
        public string TextPaymentTermAutoratingOverride { get; set; }
        public string TextPhase { get; set; }
        public string TextPickupAddressCode { get; set; }
        public string TextPickupAddressName { get; set; }
        public string TextPickupCFSCode { get; set; }
        public string TextPickupCFSName { get; set; }
        public string TextPortTransportWaybill { get; set; }
        public string TextReleaseType { get; set; }
        public string TextScreening { get; set; }
        public string TextSurplusCount { get; set; }
        public string TextWarehouseLocation { get; set; }
        //public IEnumerable<LogisticalShipmentMilestone> Milestone { get; set; }
        //public IEnumerable<LogisticalShipmentGoodOrPacks> GoodOrPacks { get; set; }
        //public IEnumerable<LogisticalContainers> Containers { get; set; }
        //public IEnumerable<dynamic> PoAttached { get; set; }
        //public IEnumerable<LogisticalShipmentTransport> Transports { get; set; }
        //public IEnumerable<LogisticalAddressDetail> AddressDetails { get; set; }
        //public IEnumerable<EDocumentation> EDocumentationDetails { get; set; }
        //public IEnumerable<LogisticalRelatedInvoice> relatedInvoices { get; set; }

    }
}

//    public class LogisticalShipmentMilestone
//    {
//        public string Description { get; set; }
//        public string ParrentJob { get; set; }
//        public int Sequence { get; set; }
//        public string EventCode { get; set; }
//        public string EstimatedDate { get; set; }
//        public string ActualStart { get; set; }
//        public string ConditionReference { get; set; }
//        public string ConditionType { get; set; }
//        public string Leg { get; set; }
//        public string Mode { get; set; }
//        public string Parent { get; set; }
//        public string Bill { get; set; }
//        public string Vessel { get; set; }
//    }
//    public class LogisticalShipmentGoodOrPacks
//    {
//        public long Pieces { get; set; }
//        public string PackType { get; set; }
//        public decimal Length { get; set; }
//        public decimal Width { get; set; }
//        public decimal Height { get; set; }
//        public string UD { get; set; }
//        public decimal Weight { get; set; }
//        public string UW { get; set; }
//        public decimal Volume { get; set; }
//        public string UV { get; set; }
//        public string Description { get; set; }
//        public string MarksAndNumber { get; set; }
//        public string Action { get; set; }
//    }

//    public class LogisticalContainers
//    {
//        public string ContainerNo { get; set; }
//        public string ShipmentNo { get; set; }
//        public string SealNo { get; set; }
//        public string ContainerType { get; set; }
//        public string ContainerMode { get; set; }
//        public string EmptyReturnedOn { get; set; }
//        public decimal TareWeight { get; set; }
//        public decimal GoodWeight { get; set; }
//        public string DeliveryMode { get; set; }
//        public string EstDelivery { get; set; }
//        public string EstReturn { get; set; }
//        public string ActReturn { get; set; }
//        public string ContainerParkEmptyReturnGateIn { get; set; }
//    }

//    public class LogisticalShipmentEDocumentation
//    {
//        public string DateAdded { get; set; }
//        public string DocumentType { get; set; }
//        public string FileName { get; set; }
//        public string Description { get; set; }
//        public string ProgDescription { get; set; }
//        public string SystemGenerated { get; set; }
//        public string Deleted { get; set; }
//    }

//    public class LogisticalShipmentTransport
//    {
//        public byte LegOrder { get; set; }
//        public string TransportMode { get; set; }
//        public string LegType { get; set; }
//        public string ForwardingConsole { get; set; }
//        public string WaybillNumber { get; set; }
//        public string VesselName { get; set; }
//        public string VoyageFlightNo { get; set; }
//        public string PortOfLoading { get; set; }
//        public string PortOfDischarge { get; set; }
//        public string ETD { get; set; }
//        public string ETA { get; set; }
//        public string ATA { get; set; }
//        public string ATD { get; set; }
//        public string BookingStatus { get; set; }
//        public string Carrier { get; set; }
//    }
//}
//public class LogisticalAddressDetail
//{
//    public string CompanyName { get; set; }
//    public List<string> Address { get; set; }
//    public string AddressType { get; set; }
//    public string Phone { get; set; }
//    public string Email { get; set; }
//    public string Fax { get; set; }

//}

//public class LogisticalRelatedInvoice
//{
//    public string InvoiceNumber { get; set; }
//    public string Issue { get; set; }
//    public string Type { get; set; }
//    public string Terms { get; set; }
//    public string InvDate { get; set; }
//    public string DueDate { get; set; }
//    public string Currency { get; set; }
//    public decimal Amount { get; set; }
//    public decimal OutstandingAmount { get; set; }
//    public string PaidDate { get; set; }
//}
