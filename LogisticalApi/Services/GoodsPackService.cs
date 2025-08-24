using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;

namespace LogisticalApi.Services
{
    public class GoodsPackService : IGoodsPackService
    {
        private readonly IMDbProductLinesRepository _productLinesRepository;

        public GoodsPackService(
           IMDbProductLinesRepository repository)
        {
            _productLinesRepository = repository;
        }

        public IEnumerable<GoodsPackDetail> GetProductLinesByShipmentId(string ShipmentNo)
        {
            return _productLinesRepository.GetProductLinesByShipmentId(ShipmentNo);
        }
    }
}
