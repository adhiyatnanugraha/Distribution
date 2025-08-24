using CargowiseLibrary.UniversalShipmentRequest;

namespace LogisticalApi.Services.Interface.IUniversal
{
    public interface IUniversalShipmentRequestService
    {
        public string GetUniversalShipmentRequestFromCargowise(DataTarget dataTarget);
    }
}
