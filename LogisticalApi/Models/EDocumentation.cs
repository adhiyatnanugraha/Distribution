using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Drawing;

namespace LogisticalApi.Models
{
    public class EDocumentation
    {
        public Guid Id { get; set; }
        public string ShipmentNo { get; set; }
        public string FileName { get; set; }
        public string DocumentType { get; set; }
        public string DatedAdded { get; set; }
    }
}
