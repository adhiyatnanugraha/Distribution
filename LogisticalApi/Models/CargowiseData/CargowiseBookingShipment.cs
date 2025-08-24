using CargowiseLibrary.UniversalShipment;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace LogisticalApi.Models.CargowiseData
{
    public record CargowiseBookingShipment
    {
        public Guid Id { get; set; }
        public UniversalShipmentData UniversalShipmentData { get; set; }
        public string DataSourceBookingKey { get; set; }
        public VendorField VendorField { get; set; }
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

    public class VendorField
    {
        public string EmailByBranch { get; set; }
        public bool WoodenPackage { get; set; }
        public string DangerousGoods { get; set; }
        public bool Battery { get; set; }
        public bool isEdit { get; set; } = false;
        public string EditDesc { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }

        [BsonRepresentation(BsonType.String)]
        public BookingStatus Status {get; set;}
        [JsonIgnore]
        public string? ResetToken { get; set; }
        [JsonIgnore]
        public DateTime? ResetTokenExpiry { get; set; }
    }

    public enum BookingStatus
    {
        Draft,
        SIRequired,
        Submitted,
        Completed
    }
}
