using CargowiseLibrary.UniversalShipment;

namespace LogisticalApi.Dtos.BookingData
{
    public class GoodsValueDto
    {
        public decimal GoodsValues { get; set; }
        public Currency GoodsValuesCurrency { get; set; }
        public decimal InsuranceValue { get; set; }
        public Currency InsuranceValueCurrency { get; set; }
        public decimal ShipperCODAmount { get; set; }
        public Currency ShipperCODAmountCurrency { get; set; }
    }
}
