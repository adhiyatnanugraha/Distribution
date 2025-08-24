using LogisticalApi.Models;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbBookingFormOptionsRepository
    {
        IEnumerable<BookingFormOptions> GetBookingFormOptions();

    }
}
