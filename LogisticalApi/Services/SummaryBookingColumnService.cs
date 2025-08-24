using LogisticalApi.Models;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;

namespace LogisticalApi.Services
{
    public class SummaryBookingColumnService : ISummaryBookingColumnService
    {
        private readonly ISummaryBookingColumnRepository repository;

        public SummaryBookingColumnService(ISummaryBookingColumnRepository repository)
        {
            this.repository = repository;
        }

        public SummaryBookingColumn CreateColumn(SummaryBookingColumn summaryBookingColumn)
        {
            return repository.CreateColumn(summaryBookingColumn);
        }

        public BookingData CreateData(BookingData bookingData, string Id)
        {
            return repository.CreateData(bookingData, Id);
        }

        public SummaryBookingColumn CreateOrUpdateColumn(SummaryBookingColumn summaryBookingColumn, string[] column)
        {
            return repository.CreateOrUpdateColumn(summaryBookingColumn, column);
        }

        public bool DeleteColumn(string Id)
        {
            return DeleteColumn(Id);
        }

        public SummaryBookingColumn GetColumn(string id)
        {
            return repository.GetColumn(id);
        }

        public IEnumerable<SummaryBookingColumn> GetColumns()
        {
            throw new NotImplementedException();
        }

        public BookingData GetData()
        {
            return repository.GetData();
        }

        public SummaryBookingColumn UpdateColumn(SummaryBookingColumn summaryBookingColumn, string id)
        {
            return repository.UpdateColumn(summaryBookingColumn, id);
        }
    }
}
