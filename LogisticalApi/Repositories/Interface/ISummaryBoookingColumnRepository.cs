using LogisticalApi.Models;

namespace LogisticalApi.Repositories.Interface
{
    public interface ISummaryBookingColumnRepository
    {
        SummaryBookingColumn CreateColumn(SummaryBookingColumn summaryBookingColumn);
        SummaryBookingColumn UpdateColumn(SummaryBookingColumn summaryBookingColumn, string id);
        SummaryBookingColumn CreateOrUpdateColumn(SummaryBookingColumn summaryBookingColumn, string[] column);
        BookingData GetData();
        BookingData CreateData(BookingData bookingData, string Id);
        bool DeleteColumn(string Id);
        SummaryBookingColumn GetColumn(string id);
    }
}


