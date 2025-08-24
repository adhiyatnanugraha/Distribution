using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Services.Interface.IUniversal
{
    public interface IUniversalShipmentDetailsService
    {
        OrderDetail createOrderDetail(CargowiseUniversalShipment universalShipment);
        ContainerShipmentDetail CreateContainerDetail(CargowiseUniversalShipment universalShipment);
        GoodsPackDetail CreateProductLines(CargowiseUniversalShipment universalShipment);
        LastMilestonesDetail CreateMilestoneDetail(CargowiseUniversalShipment universalShipment);
        TransportDetail CreateTransportDetail(CargowiseUniversalShipment universalShipment);
        ReferenceNumber CreateReferenceNumber(CargowiseUniversalShipment universalShipment);
        OrderDetail createOrderDetail(CargowiseBookingShipment bookingShipment);
        ContainerShipmentDetail CreateContainerDetail(CargowiseBookingShipment bookingShipment);
        GoodsPackDetail CreateProductLines(CargowiseBookingShipment bookingShipment);
        LastMilestonesDetail CreateMilestoneDetail(CargowiseBookingShipment bookingShipment);
        TransportDetail CreateTransportDetail(CargowiseBookingShipment bookingShipment);
        ReferenceNumber CreateReferenceNumber(CargowiseBookingShipment bookingShipment);
    }
}

