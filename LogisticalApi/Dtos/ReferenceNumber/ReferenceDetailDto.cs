using LogisticalApi.Models.ShipmentDetails;
using System.Collections.Generic;

namespace LogisticalApi.Dtos.OrderDto
{
    public class ReferenceDetailDto
    {
        public string ShipmentNo { get; init; }
        public List<ReferenceDetails> ReferenceNumbers { get; init; }
    }
}
