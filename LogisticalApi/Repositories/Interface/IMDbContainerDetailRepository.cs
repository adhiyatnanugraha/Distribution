using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbContainerDetailRepository
    {
        IEnumerable<ContainerShipmentDetail> GetContainerById(string ShipmentNo);
        ContainerShipmentDetail CreateContainerShipment(ContainerShipmentDetail containerShipmentDetail);
    }
}
