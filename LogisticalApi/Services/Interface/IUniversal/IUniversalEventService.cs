using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Services.Interface.IUniversal
{
    public interface IUniversalEventService
    {
        CargowiseBookingShipment UpdateBookingShipment(CargowiseBookingShipment booking);
    }
}
