
namespace LogisticalApi.Dtos.SummaryShipment
{
    public record SummaryShipmentDetailContainerDto
    {
        public string shipmentno { get; init; }
        public List<ContainerData> containers { get; init; }

        public record ContainerData
        {

            // * CONTAINERS
            public string ContainerName { get; init; }
            public string ContainerShipment { get; init; }
            public string ContainerSeal { get; init; }
            public string ContainerContainerType { get; init; }
            public string ContainerContainerMode { get; init; }
            public string ContainerEmptyReturnedOn { get; init; }
            public string ContainerTareWeight { get; init; }
            public string ContainerWeight { get; init; }
            public string ContainerDeliveryMode { get; init; }
            public string ContainerEstDelivery { get; init; }
            public string ContainerEstReturn { get; init; }
            public string ContainerActReturn { get; init; }
        }


    }
}