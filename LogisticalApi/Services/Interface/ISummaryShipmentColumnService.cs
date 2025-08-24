using LogisticalApi.Models;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Services
{
    public interface ISummaryShipmentColumnService
    {
        SummaryShipmentColumn CreateColumn(SummaryShipmentColumn summaryShipmentColumn);
        SummaryShipmentColumn CreateOrUpdateColumn(SummaryShipmentColumn summaryShipmentColumn, string[] column);
        bool DeleteColumn(string Id);
        SummaryShipmentColumn GetColumn(string id);
        IEnumerable<SummaryShipmentColumn> GetColumns();
        SummaryShipmentColumn UpdateColumn(SummaryShipmentColumn summaryShipmentColumn, string id);
    }
}
