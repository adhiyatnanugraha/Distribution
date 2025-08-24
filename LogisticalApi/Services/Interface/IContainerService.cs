using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Services.Interface
{
    public interface IContainerService
    {
        CargowiseContainerShipment GetContainer(Guid id);
        CargowiseContainerShipment GetContainerByContainerNumber(string containerNumber);
        CargowiseContainerShipment UpdateContainerShipment(CargowiseContainerShipment container);
        CargowiseContainerShipment CreateContainerShipment(CargowiseContainerShipment container);
        object GetContainerFromCW(List<object> containerNumbers);
        Task<object> GetAllContainers();
    }
}
