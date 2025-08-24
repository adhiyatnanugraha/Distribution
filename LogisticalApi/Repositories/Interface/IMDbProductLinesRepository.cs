using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbProductLinesRepository
    {
        IEnumerable<GoodsPackDetail> GetProductLinesByShipmentId(string ShipmentNo);
        IEnumerable<GoodsPackDetail> CreateProductLines(GoodsPackDetail productLine);
        GoodsPackDetail CreateAndUpdateProductLinesOnDB(GoodsPackDetail productLine);
    }
}
