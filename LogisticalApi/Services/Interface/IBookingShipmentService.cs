using CargowiseLibrary.NativeCountry;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.LoglinesPreview;
using LogisticalApi.Models.Staff;

namespace ControlGlobalApi.Services.Interface
{
    public interface IBookingShipmentService
    {
        Task<IEnumerable<LoglinesBooking>> GetLoglinesBookings(CurrentStaff staff,PaginationFilterDto validFilter, BookingFilterDto? bookingFilter);
        IEnumerable<CargowiseBookingShipment> UniversalShipmentSearch(string dataSource, string organization, string role);
        IEnumerable<CargowiseBookingShipment> UniversalShipmentSearch(FilterBooking dataSource, string organization, string role);
        IEnumerable<CargowiseBookingShipment> UniversalShipmentFilter(List<FilterShipment> filter, string organization, string role);
        IEnumerable<CargowiseBookingShipment> UniversalShipmentFilterSearch(List<FilterShipment> filter, string search, string organization, string role);
        CargowiseBookingShipment GetUniversalShipment(string shipmentno);
        Task<object> GetBookingMilestone(CurrentStaff staff, string shipmentId);
        LoglinesBookingDetails GetLoglinesBooking(string bookingNo);
        CargowiseBookingShipment UpdateBookingShipment(CargowiseBookingShipment univ);
        LoglinesBookingDetails UpdateBookingShipment(UpdateBookingDto updateBooking, CurrentStaff currentStaff);
        object CreateBookingShipment(LoglinesBookingCreate booking, Guid user);
        IEnumerable<BookingFormOptions> getBookingFormOptions();
        object GetBookingShipmentXMLData();
        object RequestBookingFromCW(List<string> bookingList, string? cwCompanyId);
        Object GetCreateBookingMetadata(string? mode, string? country, string? origin, string? destination, string? currency, string? company, string? container);
        Object GetContactOfCompany(string pk);
        Task<int> GetTotalBookingNumber(CurrentStaff staff, PaginationFilterDto? filter = null);
        Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter); 
        Task<object> GetMilestoneStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter);

        Task<CargowiseBookingShipment> DraftBookingShipment (LoglinesBookingCreate booking, Guid user);
        CargowiseBookingShipment BookingShipmentMapping(LoglinesBookingCreate book, Guid userId);
    }
}
