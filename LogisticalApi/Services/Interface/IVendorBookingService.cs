using LogisticalApi.Dtos;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.LoglinesPreview;
using LogisticalApi.Models.Staff;

namespace ControlGlobalApi.Services.Interface
{
    public interface IVendorBookingService
    {
        Task<IEnumerable<VendorBooking>> GetVendorBookings(CurrentStaff staff,PaginationFilterDto validFilter, BookingFilterDto? bookingFilter);
        IEnumerable<CargowiseBookingShipment> UniversalShipmentSearch(string dataSource, string organization, string role);
        IEnumerable<CargowiseBookingShipment> UniversalShipmentSearch(FilterBooking dataSource, string organization, string role);
        IEnumerable<CargowiseBookingShipment> UniversalShipmentFilter(List<FilterShipment> filter, string organization, string role);
        IEnumerable<CargowiseBookingShipment> UniversalShipmentFilterSearch(List<FilterShipment> filter, string search, string organization, string role);
        CargowiseBookingShipment GetUniversalShipment(string shipmentno);
        VendorBookingDetails GetVendorBooking(string bookingNo);
        CargowiseBookingShipment UpdateVendorBooking(CargowiseBookingShipment univ);
        VendorBookingDetails UpdateVendorBooking(UpdateBookingDto updateBooking, CurrentStaff currentStaff, bool isDraft = true);
        Task<object> CreateVendorBooking(VendorBookingCreate booking, Guid user);
        object SubmitDraftVendorBooking(string draftNo, Guid user);
        Task<CargowiseBookingShipment> DraftVendorBooking(VendorBookingCreate book, Guid user);
        IEnumerable<BookingFormOptions> getBookingFormOptions();
        object GetBookingShipmentXMLData();
        object RequestBookingFromCW(List<string> bookingList, string? cwCompanyId, VendorField? vendorField = null);
        Object GetCreateBookingMetadata(string? mode, string? country, string? origin, string? destination, string? currency, string? company, string? container);
        Object GetContactOfCompany(string pk);
        bool ConvertToSI(string bookingNo);
        bool UpdateStatus(string bookingNo);
        Task<int> GetTotalVendorBookingNumber(CurrentStaff staff, PaginationFilterDto? filter = null);
        Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter, BookingFilterDto? bookingFilter);
        Task<object> GetMilestoneStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter);
        bool UpdateBookingMilestone(Guid user, string bookingNo, string eventCode, string description);
    }
}
