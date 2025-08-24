using CommunityToolkit.HighPerformance.Buffers;

namespace LogisticalApi.Helpers
{
    public class ContainerModeMetadata
    {
        public string Active { get; set; }
        public string Code { get; set; } // 40GP, 40HC
        public string Description { get; set; }
        public string Mode { get; set; } // AIR, SEA, ROA, RAI
        public string ContainerType { get; set; } // ACN, DRY, -
        public string IATAClass { get; set; }
        public string TEU { get; set; }
    }
}
