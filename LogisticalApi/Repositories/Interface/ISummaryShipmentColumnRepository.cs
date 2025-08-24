using LogisticalApi.Models;
using System;

namespace LogisticalApi.Repositories.Interface
{
    public interface ISummaryShipmentColumnRepository
    {
        SummaryShipmentColumn CreateColumn(SummaryShipmentColumn summaryShipmentColumn);
        SummaryShipmentColumn UpdateColumn(SummaryShipmentColumn summaryShipmentColumn, string id);
        SummaryShipmentColumn CreateOrUpdateColumn(SummaryShipmentColumn summaryShipmentColumn, string[] column);
        bool DeleteColumn(string Id);
        SummaryShipmentColumn GetColumn(string id);
    }
}
