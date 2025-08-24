using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;

namespace LogisticalApi.Services
{
    public class OrderService : IOrderService
    {
        private readonly IMDbOrderDetailsRepository _orderRepository;

        public OrderService(
           IMDbOrderDetailsRepository repository)
        {
            _orderRepository = repository;
        }

        public IEnumerable<OrderDetail> GetOneByShipmentId(string ShipmentNo)
        {
            return _orderRepository.GetOneByShipmentId(ShipmentNo);
        }
    }
}
