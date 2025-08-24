namespace LogisticalApi.Dtos.ContainerData
{
    public class ContainerDataDto
    {
        public string ShipmentNo { get; init; }
        public string ContainerNo { get; init; }
        public string SealNo { get; init; }
        public string ContainerType { get; init; }
        public string ContainerMode { get; init; }
        public string EmptyReturnedOn { get; init; }
        public string TareWeight { get; init; }
        public string Weight { get; init; }
        public string DeliveryMode { get; init; }
        public string DeliveryEst { get; init; }
        public string ReturnEst { get; init; }
        public string ReturnAct { get; init; }
        public string Count { get; init; }
    }
}
