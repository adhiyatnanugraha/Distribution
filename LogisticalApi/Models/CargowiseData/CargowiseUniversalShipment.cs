using CargowiseLibrary.UniversalShipment;
using MongoDB.Bson.Serialization.Attributes;

namespace LogisticalApi.Models.CargowiseData
{
    [BsonIgnoreExtraElements]
    public record CargowiseUniversalShipment
    {
        public Guid Id { get; set; }
        public UniversalShipmentData UniversalShipmentData { get; set; }
        public CargowiseUniversalShipmentExcel CargowiseUniversalShipmentExcel { get; set; }
        public string DataSourceShipmentKey { get; set; }
        public string DataSourceConsolKey { get; set; }
        public string DataSourceCustomDeclarationKey { get; set; }
        public string SftpFileName { get; set; }
        public string SupplierInvoice { get; set; }
        public string RouteCode { get; set; } = string.Empty;
        public Status Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime DocumentUpdatedAt { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? DeletedBy { get; set; }
        public Guid StatusId { get; set; }
        public ImportantShipment ImportantShipment { get; set; }
        public CargowiseUniversalDocumentRequest[] cargowiseUniversalDocumentRequest { get; set; }
        
        // -----------

    }
    public enum Status
    {
        AheadOfSchedule,
        OnSchadule,
        Delayed,
        Pending
    }
}
