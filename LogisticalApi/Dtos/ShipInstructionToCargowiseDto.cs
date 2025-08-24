using System.Xml.Serialization;
using CargowiseLibrary.UniversalShipment;

namespace LogisticalApi.Dtos
{

    [XmlRoot("UniversalShipment")]
    public class ShipInstructionToCargowiseUniversalShipmentDataDto
    {
        [XmlElement("Shipment")]
        public ShipInstructionToCargowiseShipmentDto Shipment { get; set; }
    }

    [XmlRoot("Shipment")]
    public class ShipInstructionToCargowiseShipmentDto
    {
        public string BookingConfirmationReference { get; set; }
        public ServiceLevel ServiceLevel { get; set; }
        public decimal TotalWeight;
        public UnitOfWeight TotalWeightUnit;
        public decimal TotalVolume;
        public UnitOfVolume TotalVolumeUnit;
        public decimal ActualChargeable { get; set; }
        public IncoTerm ShipmentIncoTerm { get; set; }
        public string AdditionalTerms { get; set; }
        public decimal GoodsValue { get; set; }
        public Currency GoodsValueCurrency { get; set; }
        public decimal InsuranceValue { get; set; }
        public Currency InsuranceValueCurrency { get; set; }
        public string MarksAndNumbers { get; set; }
        public string GoodsDescription { get; set; }
        public UNLOCO PortOfLoading { get; set; }
        public UNLOCO PortOfDischarge { get; set; }
        public ShipInstructionToCargowiseLocalProcessing LocalProcessing { get; set; }
        public ShipmentNoteCollection NoteCollection { get; set; }
        public ShipmentPackingLineCollection PackingLineCollection { get; set; }
        public int OuterPacks { get; set; }
        public ShipmentContainerCollection ContainerCollection { get; set; }
        [XmlArrayItem("SubShipment")]
        public ShipInstructionToCargowiseShipmentDto[] SubShipmentCollection { get; set; }
        public DataContext DataContext { get; set; }
    }

    public class ShipInstructionToCargowiseLocalProcessing {
        [XmlArrayItem("OrderNumber")]
        public ShipmentLocalProcessingOrderNumber[] OrderNumberCollection { get; set; }
    }
}
