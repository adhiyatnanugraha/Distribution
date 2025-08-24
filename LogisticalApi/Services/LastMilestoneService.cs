using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;

namespace LogisticalApi.Services
{
    public class LastMilestoneService : ILastMilestoneService
    {
        private readonly IMDbLastMilestoneDetailRepository milestoneDetailRepository;
        public LastMilestoneService(
           IMDbLastMilestoneDetailRepository repository)
        {
            milestoneDetailRepository = repository;
        }

        public IEnumerable<LastMilestonesDetail> GetMilestone(string ShipmentNo)
        {
            return milestoneDetailRepository.GetMilestoneByShipmentId(ShipmentNo);
        }
    }
}
