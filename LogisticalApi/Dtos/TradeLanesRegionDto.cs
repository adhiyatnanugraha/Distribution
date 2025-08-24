using System;
using System.Collections.Generic;

namespace LogisticalApi.Dtos
{
    public class TradeLanesRegionDto
    {
        public List<RegionDto> Region { get; set; } = new List<RegionDto>();
        public RegionDto Others { get; set; } = new RegionDto();

        public RegionAggSummary Summary { get; set; } = new RegionAggSummary();
    }

    public class RegionDto
    {
        public string Id { get; set; }
        public string RegionName { get; set; }
        public int TotalShipmentPrev { get; set; } = 0;
        public int TotalShipmentCurrent { get; set; } = 0;
        public decimal TotalRevenuePrev { get; set; } = decimal.Zero;
        public decimal TotalRevenueCurrent { get; set; } = decimal.Zero;
        public decimal TotalGPPrev { get; set; } = decimal.Zero;
        public decimal TotalGPCurrent { get; set; } = decimal.Zero;
        public double TotalWeightPrev { get; set; } = 0;
        public double TotalWeightCurrent { get; set; } = 0;
        public double TotalVolumePrev { get; set; } = 0;
        public double TotalVolumeCurrent { get; set; } = 0;
    }

    public class RegionAggSummary
    {
        public int OverallShipments { get; set; } 
        public int ShipmentDifference { get; set; }
        public int OverallRegions { get; set; }
        public int RegionDifference { get; set; }
    }
}