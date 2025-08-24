using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbContainerShipmentRepository
    {
        CargowiseContainerShipment GetContainerShipment(Guid id);
        CargowiseContainerShipment GetContainerByContainerNumber(string containerNumber);
        CargowiseContainerShipment UpdateContainerShipment(CargowiseContainerShipment containerShipment);
        CargowiseContainerShipment CreateContainerShipment(CargowiseContainerShipment containerShipment);
    }
}
