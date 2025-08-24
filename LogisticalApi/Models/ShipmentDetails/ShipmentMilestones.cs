using CargowiseLibrary.UniversalShipment;

namespace LogisticalApi.Models.ShipmentDetails
{
    public class ShipmentMilestones
    {
        public string MilestonesParentJob { get; set; }
        public Milestone[] milestone { get; set; }
    }
}
