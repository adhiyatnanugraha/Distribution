using System;

namespace LogisticalApi.Models
{
    public class SummaryShipmentColumn
    {
        public Guid Id { get; set; }
        public string User_id { get; set; }
        public string[] Column { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
    }
}
