
using LogisticalApi.Services.Interface;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Models.ShipmentDetails;

namespace ControlGlobalApi.Services
{
    

    public class ReferenceService : IReferenceService
    {
        private readonly IMDbReferenceNumberRepository referenceRepository;


        public ReferenceService(
           IMDbReferenceNumberRepository repository)
        {
            this.referenceRepository = repository;
        }

        public IEnumerable<ReferenceNumber> GetOneByShipmentId(string ShipmentNo)
        {
            return referenceRepository.GetOneById(ShipmentNo);
        }
    }
}
