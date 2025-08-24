using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Dtos
{
    public class OrderDetailDto
    {
        public string ShipmentNo { get; init; }
        public List<OrderLineDetails> Orders { get; init; }
    }
}
