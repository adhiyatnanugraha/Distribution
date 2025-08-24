using CargowiseLibrary.UniversalDocumentRequest;
using CargowiseLibrary.UniversalEvent;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace LogisticalApi.Models.CargowiseData
{
    public class CargowiseSimpleUniversalDocumentRequest
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [JsonIgnore]
        public string Id { get; set; }
        public string JobKey { get; set; }
        [BsonRepresentation(BsonType.String)]
        public CargowiseJobType JobType { get; set; }
        public DocumentType DocumentType { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public byte[] FileData { get; set; }

        // MONGODB
        public DateTime? CreatedAt { get; set; }
        [JsonIgnore]
        public DateTime? UpdatedAt { get; set; }
        [JsonIgnore]
        public DateTime? DeletedAt { get; set; }
        [JsonIgnore]
        public string CreatedBy { get; set; }
        [JsonIgnore]
        public string? UpdatedBy { get; set; }
        [JsonIgnore]
        public string? DeletedBy { get; set; }
    }
}
