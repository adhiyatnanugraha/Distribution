using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Services.Interface
{
    public interface IGoodsPackService
    {
        IEnumerable<GoodsPackDetail> GetProductLinesByShipmentId(string ShipmentNo);
    }
}
