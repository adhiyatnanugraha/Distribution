using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;

namespace LogisticalApi.Services
{
    public class TransportDetailService : ITransportDetailService
    {
        private readonly IMDbTransportDetailRepository _transportRepository;

        public TransportDetailService(
           IMDbTransportDetailRepository repository)
        {
            _transportRepository = repository;
        }

        public TransportDetail GetTransportDetails(string ShipmentNo)
        {
            return _transportRepository.GetAllTransportByShipmentId(ShipmentNo);
        }
    }
}
