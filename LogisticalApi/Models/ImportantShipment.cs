using CargowiseLibrary.UniversalShipment;

namespace LogisticalApi.Models
{
    public record ImportantShipment
    {

        // ----------- 
        public Shipment Subshipment { get; set; }

        public string CFSReferenseNo { get; set; }
        public string CommercialInvoiceNo { get; set; }
        public string ContainerNo { get; set; }
        public string CommodityCode { get; set; }
        public string CommonNumber { get; set; }
        public string PackQuantity { get; set; }
        //public string ServiceLevel { get; set; }
        public string AdditionalReference { get; set; }
        public string CFSReference { get; set; }
        public string HouseBill { get; set; }
        public string ContainerNumber { get; set; }
        public string ItemId { get; set; }
        public string InterimReceiptNumber { get; set; }
        public string InvoiceLineProductCode { get; set; }
        public string OrderNo { get; set; }
        public string WarehouseLocation { get; set; }
        public string PacklineExport { get; set; }
        public string PacklineImport { get; set; }
        public string PacklineReference { get; set; }
        public string HBLBookingStatus { get; set; }
        public string BookingDate { get; set; }
        public string CustomerEntryStatus { get; set; }
        public string Incoterm { get; set; }
        public string ShowTranshipCross { get; set; }
        public string OnBoard { get; set; }
        public string PickupAgent { get; set; }
        public string DeliveryAgent { get; set; }
        public string ReceivedDate { get; set; }
        public string AdditionalRefNoIssueDate { get; set; }
        public string CustomEntryAuthorization { get; set; }
        public string FirstPortofArrivalDate { get; set; }
        public string SendersLocalClient { get; set; }
        public string ETA { get; set; }
        public string ETD { get; set; }
        public string HouseBillIssueDate { get; set; }
        public string PickUpDate { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Importer { get; set; }
        public string JobNumber { get; set; }

        public string DeliveryAddress { get; set; }
        public string DeliveryAddress2 { get; set; }
        public string DeliveryPostCode { get; set; }
        public string CompanyName { get; set; }

        public string ConsigneeCompanyName { get; set; }
        public string ConsigneeAddress { get; set; }
        public string Consignee { get; set; }
        public string ConsignorCompanyName { get; set; }
        public string ConsignorAddress { get; set; }
        public string Consignor { get; set; }
        public string ConsignorAdditionalAddress { get; set; }
        public string ConsignorAddress2 { get; set; }
        public string ConsignorCity { get; set; }
        public string ConsignorState { get; set; }
        public string ConsignorPoBox { get; set; }
        public string ConsignorCountry { get; set; }
        public string ConsignorNumber { get; set; }
        public string ConsigneeAdditionalAddress { get; set; }
        public string ConsigneeAddress2 { get; set; }
        public string ConsigneeCity { get; set; }
        public string ConsigneeState { get; set; }
        public string ConsigneePoBox { get; set; }
        public string ConsigneeCountry { get; set; }
        public string ConsigneeNumber { get; set; }
        public string ArrivalName { get; set; }
        public string ArrivalAdditionalAddress { get; set; }
        public string ArrivalAddress1 { get; set; }
        public string ArrivalCity { get; set; }
        public string ArrivalState { get; set; }
        public string ArrivalPoBox { get; set; }
        public string FCLAvailable { get; set; }
        public string StorageCommence { get; set; }
        public string PickupEst { get; set; }
        public string PickupRequired { get; set; }
        public string PickupeCartageAdvised { get; set; }
        public string PickupAddress { get; set; }
        public string PickupCity { get; set; }
        public string PickupState { get; set; }
        public string PickupPostcode { get; set; }
        public string PickupCountry { get; set; }
        public string PickupEquipment { get; set; }
        public int CartageDropDownMode { get; set; }
        public int ReqBillingParty { get; set; }
        public string PickupGoods { get; set; }
        public string GoodsValue { get; set; }
        public string DeliveryDate { get; set; }
        public string DeliveryRequired { get; set; }
        public string DeliveryeCartageAdvised { get; set; }
        public string DeliveryGoods { get; set; }
        public string InsuranceValue { get; set; }
        public string ContainerType { get; set; }
        public string ShipperRef { get; set; }
        public string Product { get; set; }
        public string ProductCode { get; set; }
        public string QP { get; set; }
        public string IFIP { get; set; }
        public string EidoCarrier { get; set; }
        public string Vessel { get; set; }
        public string Vessell { get; set; }
        public string VoyageFlightNo { get; set; }
        public string OrderLineLink { get; set; }
        public string Bill { get; set; }
        public string OwnerRef { get; set; }
        public string OrderRef { get; set; }
        public string OrderNumber { get; set; }

        public string ServiceLevel { get; set; }
        public string AdditionalTerms { get; set; }
        public string ReleaseType { get; set; }
        public string ChargesApply { get; set; }
        public string Notes { get; set; }

        // 
        public string TransportMode { get; set; }
        public string ShipmentType { get; set; }
        public string TotalWeight { get; set; }
        public string TotalPacks { get; set; }
        public string TotalVolume { get; set; }
        public string PackType { get; set; }
        public string UQ { get; set; }
        public string ShipperName { get; set; }
        public string LastMilestoneDesc { get; set; }
        public DateTime ISOETA { get; set; }
        public DateTime ISOETD { get; set; }
        public DateTime ISODeliveryTime { get; set; }
        public DateTime ISOPickupTime { get; set; }
        public DateTime ISOBookingDate { get; set; }
        public string DeclarationCountry { get; set; }

        // 

    }
}
