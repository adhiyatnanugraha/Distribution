using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Services.Interface
{
    public interface ITransportDetailService
    {
        TransportDetail GetTransportDetails(string ShipmentNo);
    }
}

