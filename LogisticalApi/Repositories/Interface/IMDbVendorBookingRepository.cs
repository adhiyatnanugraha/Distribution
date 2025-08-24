using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbVendorBookingRepository
    {
        CargowiseBookingShipment CreateVendorBooking(CargowiseBookingShipment univ);
        CargowiseBookingShipment GetVendorBooking(Guid id);
        CargowiseBookingShipment GetVendorBookingByDataSourceKey(string key);
        Task<CargowiseBookingShipment> GetVendorBookingByShipperRef(string shipperReference);
        CargowiseBookingShipment GetVendorBookingByJobNo(string jobno);
        CargowiseBookingShipment GetVendorBookingByBookNo(string bookNo);
        Task<string> GetVendorBookingDraftPrefixAsync(string key);
        Task<IEnumerable<CargowiseBookingShipment>> GetVendorBooking(CurrentStaff staff, PaginationFilterDto validFilter,BookingFilterDto? bookingFilter);
        IEnumerable<CargowiseBookingShipment> GetVendorBookingRefresh();
        IEnumerable<CargowiseBookingShipment> GetVendorBookingWithPagination(int skip, int limit);
        IEnumerable<CargowiseBookingShipment> VendorBookingFilter(List<FilterShipment> filterData, string organization, string role);
        IEnumerable<CargowiseBookingShipment> VendorBookingFilterSearch(List<FilterShipment> filterData, string search, string organization, string role);
        IEnumerable<CargowiseBookingShipment> VendorBookingSearch(string search, string organization, string role);
        IEnumerable<CargowiseBookingShipment> BookingTest(FilterBooking search, string organization, string role);
        List<CargowiseBookingShipment> VendorBookingSearchByDataSource(DataSource dataSource);
        CargowiseBookingShipment GetVendorBookingSearchByDataSource(DataSource dataSource);
        CargowiseBookingShipment UpdateVendorBooking(CargowiseBookingShipment univ);
        CargowiseBookingShipment UpdateShippingInstruction(CargowiseBookingShipment univ);
        Task<int> GetTotalVendorBookingNumber(CurrentStaff staff, PaginationFilterDto? filterDto);
        bool DeleteVendorBooking(string bookId);
        bool DeleteDraftByBookNo(string draftNo);
        Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter, BookingFilterDto? bookingFilter);
        Task<object> GetMilestoneStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter);
    }
}
