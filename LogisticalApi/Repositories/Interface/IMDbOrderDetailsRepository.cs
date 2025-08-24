using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbOrderDetailsRepository
    {
        IEnumerable<OrderDetail> GetOneByShipmentId(string ShipmentNo);
        IEnumerable<OrderDetail> CreateOne(OrderDetail orderDetail);
        OrderDetail CreateAndUpdateOneOnDB(OrderDetail orderDetail);

    }
}
