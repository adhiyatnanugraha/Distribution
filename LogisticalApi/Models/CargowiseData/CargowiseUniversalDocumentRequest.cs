using CargowiseLibrary.UniversalEvent;

namespace LogisticalApi.Models.CargowiseData
{
    public class CargowiseUniversalDocumentRequest
    {
        public Guid? Id { get; set; }
        public string DataSourceShipmentKey { get; set; }
        public string DataSourceConsolKey { get; set; }
        public string DataSourceCustomDeclarationKey { get; set; }
        public AttachedDocument? AttachedDocument { get; set; }
        public string AwsDocument { get; set; }
        public bool IsUploaded { get; set; }
        public DateTime? UploadedTime { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public string? DeletedBy { get; set; }
        public string Description { get; set; }
    }
}
