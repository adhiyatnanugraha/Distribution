using CargowiseLibrary.UniversalShipment;
using DocumentFormat.OpenXml.Office.CoverPageProps;
using MongoDB.Bson.Serialization.Attributes;

namespace LogisticalApi.Repositories.MongoDb
{
    public class ConsolContainer
    {
        [BsonElement("ContainerNumber")]
        public string ContainerNumber { get; set; } = "";
        [BsonElement("ContainerType")]
        public ContainerContainerType? ContainerType { get; set; } = null;
        [BsonElement("TransportMode")]
        public CodeDescriptionPair? TransportMode { get; set; } = null;
        [BsonElement("ETD")]
        public string ETD { get; set; } = "";
        [BsonElement("ETA")]
        public string ETA { get; set; } = "";
        [BsonElement("ATD")]
        public string ATD { get; set; } = "";
        [BsonElement("ATA")]
        public string ATA { get; set; } = "";
        [BsonElement("ContainerMilestone")]
        public Milestone[] ContainerMilestone { get; set; } = new Milestone[] { };
        [BsonElement("PortOfLoading")]
        public UNLOCO? PortOfLoading { get; set; } = null;
        [BsonElement("PortOfDischarge")]
        public UNLOCO? PortOfDischarge { get; set; } = null;
        [BsonElement("ContainerMode")]
        public ContainerMode? ContainerMode { get; set; } = null;
        [BsonElement("Deliverymode")]
        public string Deliverymode { get; set; } = "";
        [BsonElement("ConsolNumber")]
        public string ConsolNumber { get; set; } = "";
        [BsonElement("Seal")]
        public string Seal { get; set; } = "";
        [BsonElement("VesselName")]
        public string VesselName { get; set; } = "";
        [BsonElement("VoyageFlightNo")]
        public string VoyageFlightNo { get; set; } = "";
        [BsonElement("RelatedShipment")]
        public List<List<string>> RelatedShipmentNumber { get; set; } = new List<List<string>>();
        public string LastMilestoneStatus{ get; set; } = "";
        public UNLOCO FirstTransportLegLoadingPort { get; set; } = new UNLOCO();
        public UNLOCO LastTransportLegDischargePort { get; set; } = new UNLOCO();
    }
}
