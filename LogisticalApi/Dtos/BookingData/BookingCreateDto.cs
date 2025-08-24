
namespace LogisticalApi.Dtos.BookingData
{
    public class BookingCreateDto
    {
        public PickupFromDto PickupFrom { get; set; }
        public DeliveryToDto DeliveryTo { get; set; }
        public DetailInformationDto DetailInformation { get; set; }
        public GoodsValueDto GoodsValue { get; set; }
        public AdditionalInformationDto AdditionalInformation { get; set; }
        public ContainerDto[] ContainerList { get; set; }
        public GoodsPackDto[] GoodPacksList { get; set; }
        public AttachedOrderDto[] AttachedOrderList { get; set; }
        public ReferenceDto[] RefereceList { get; set; }
    }

}
