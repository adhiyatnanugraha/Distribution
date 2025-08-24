using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Dtos.SummaryShipment
{
    public record BookingShipmentDetailDto
    {
        public string Consignor { get; init; }
        public string ConsignorContact { get; init; }
        public string Consignee { get; init; }
        public string ConsigneeContact { get; init; }
        public string Origin { get; init; }
        public string Destination { get; init; }
        public string JobNo { get; init; }
        public string TransportMode { get; init; }
        public string BookingDate { get; init; }
        public DateTime ISOBookingDate { get; init; }
        public string ETD { get; init; }
        public DateTime ISOETD { get; init; }
        public string ETA { get; init; }
        public DateTime ISOETA { get; init; }

        public string ShipperRefNo { get; init; }
        public string GoodsDescription { get; init; }
        public string GoodsPickup { get; init; }
        public string GoodsDelivered { get; init; }
        public string DetailedGoodsDescription { get; init; }
        public string GoodsValue { get; init; }
        public string InsuranceValue { get; init; }
        public string ShipperCODAmount { get; init; }
        public string WarehouseRec { get; init; }
        public string[] PickupFrom { get; init; }
        public string EstimatedPickup { get; init; }
        public DateTime ISOEstimatedPickup { get; init; }
        public string PickupCartageAdvised { get; init; }
        public string PickuRequiredBy { get; init; }
        public string[] DeliverTo { get; init; }
        public string EstimatedDelivery { get; init; }
        public DateTime ISOEstimatedDelivery { get; init; }
        public string DeliveryRequiredBy { get; init; }
        public string CartageDropDownMode { get; init; }
        public string ServiceLevel { get; init; }
        public string Incoterm { get; init; }
        public string AdditionalTerm { get; init; }
        public string ReqBillingParty { get; init; }
        public string ChargesApply { get; init; }
        public string ReleaseType { get; init; }
        public string OnBoard { get; init; }
        public string PickupAgent { get; init; }
        public string DeliveryAgent { get; init; }
        public string CustomsNo { get; init; }
        public string MarksNumbers { get; init; }
        public string SpecialInstructions { get; init; }
        public string VesselName { get; init; }
        public string VoyageFlight { get; init; }
        public CargowiseUniversalDocumentRequest[] CargowiseUniversalDocumentRequest { get; set; }
        // 
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public DateTime? DeletedAt { get; init; }
        public Guid CreatedBy { get; init; }
        public Guid? UpdatedBy { get; init; }
        public Guid? DeletedBy { get; init; }
        public string LastEditedTime { get; init; }
        public string LastEdit { get; init; }

        // 

    }
}