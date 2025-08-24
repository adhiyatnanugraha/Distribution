using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Services.Interface
{
    public interface IOrderService
    {
        IEnumerable<OrderDetail> GetOneByShipmentId(string ShipmentNo);
    }
}

