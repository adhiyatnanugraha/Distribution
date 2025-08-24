using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Services.Interface
{
    public interface ILastMilestoneService
    {
        IEnumerable<LastMilestonesDetail> GetMilestone(string ShipmentNo);
    }
}
