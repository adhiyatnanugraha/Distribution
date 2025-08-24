using CargowiseLibrary.UniversalShipment;

namespace LogisticalApi.Models.ShipmentDetails
{
    public class GoodsPackDetail
    {
        public Guid Id { get; set; }
        public string ShipmentNo { get; set; }
        public string Organization { get; set; }
        public string UnivShipment_id { get; set; }
        public string CurrencyProduct { get; set; }
        public List<PackingLine> GoodsPacks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? DeletedBy { get; set; }
    }
}
