using CargowiseLibrary.UniversalShipment;
using System;

namespace LogisticalApi.Models
{
    public record SSE   


    {
        public Guid Id { get; set; }
        public string current_index { get; set; } 
        public string gap_index { get; set; } 
        public DateTime last_update { get; set; }
        //public DateTime previous_update { get; init; } // ????
    }
}
