using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbTransportDetailRepository
    {
        TransportDetail GetAllTransportByShipmentId(string ShipmentNo);
        TransportDetail CreateTransportDetail(TransportDetail transportDetail);
        TransportDetail CreateAndUpdateTransportDetailOnDB(TransportDetail transportDetail);

    }
}
