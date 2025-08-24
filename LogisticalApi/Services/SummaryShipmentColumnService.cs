using LogisticalApi.Models;
using LogisticalApi.Repositories.Interface;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Services
{
    public class SummaryShipmentColumnService : ISummaryShipmentColumnService
    {
        private readonly ISummaryShipmentColumnRepository repository;

        public SummaryShipmentColumnService(ISummaryShipmentColumnRepository repository)
        {
            this.repository = repository;
        }

        public SummaryShipmentColumn CreateColumn(SummaryShipmentColumn summaryShipmentColumn)
        {
            return repository.CreateColumn(summaryShipmentColumn);
        }

        public SummaryShipmentColumn CreateOrUpdateColumn(SummaryShipmentColumn summaryShipmentColumn, string[] column)
        {
            return repository.CreateOrUpdateColumn(summaryShipmentColumn, column);
        }

        public bool DeleteColumn(string Id)
        {
            throw new NotImplementedException();
        }

        public SummaryShipmentColumn GetColumn(string id)
        {
            return repository.GetColumn(id);
        }

        public IEnumerable<SummaryShipmentColumn> GetColumns()
        {
            throw new NotImplementedException();
        }

        public SummaryShipmentColumn UpdateColumn(SummaryShipmentColumn summaryShipmentColumn, string id)
        {
            return repository.UpdateColumn(summaryShipmentColumn, id);
        }
    }
}
