using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbLastMilestoneDetailRepository
    {
        IEnumerable<LastMilestonesDetail> GetMilestoneByShipmentId(string ShipmentNo);
        IEnumerable<LastMilestonesDetail> CreateMilestoneDetail(LastMilestonesDetail lastMilestonesDetails);
        LastMilestonesDetail CreateAndUpdateMilestoneDetailOnDB(LastMilestonesDetail lastMilestonesDetails);
    }
}
