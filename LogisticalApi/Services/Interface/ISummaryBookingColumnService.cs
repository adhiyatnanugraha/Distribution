using LogisticalApi.Models;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Services.Interface
{
    public interface ISummaryBookingColumnService
    {
        SummaryBookingColumn CreateColumn(SummaryBookingColumn summaryBookingColumn);
        SummaryBookingColumn CreateOrUpdateColumn(SummaryBookingColumn summaryBookingColumn, string[] column);
        BookingData GetData();
        BookingData CreateData(BookingData bookingData, string Id);
        bool DeleteColumn(string Id);
        SummaryBookingColumn GetColumn(string id);
        IEnumerable<SummaryBookingColumn> GetColumns();
        SummaryBookingColumn UpdateColumn(SummaryBookingColumn summaryBookingColumn, string id);
    }
}
