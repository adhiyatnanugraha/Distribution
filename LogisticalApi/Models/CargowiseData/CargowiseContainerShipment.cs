using CargowiseLibrary.UniversalShipment;

namespace LogisticalApi.Models.CargowiseData
{
    public record CargowiseContainerShipment
    {
        public Guid Id { get; set; }
        public UniversalShipmentData UniversalShipmentData { get; set; }
        public string DatasourceContainerKey { get; set; }
        public string SftpFileName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime DocumentUpdatedAt { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? DeletedBy { get; set; }
        public Guid StatusId { get; set; }
        public CargowiseUniversalDocumentRequest[] cargowiseUniversalDocumentRequest { get; set; }
    }
}
