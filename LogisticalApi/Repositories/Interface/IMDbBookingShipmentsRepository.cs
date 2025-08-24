using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbBookingShipmentsRepository
    {
        CargowiseBookingShipment CreateBookingShipment(CargowiseBookingShipment univ);
        CargowiseBookingShipment GetBookingShipment(Guid id);
        CargowiseBookingShipment GetBookingShipmentByDataSourceKey(string key);
        CargowiseBookingShipment GetBookingShipmentByJobNo(string jobno);
        CargowiseBookingShipment GetBookingShipmentByBookNo(string bookNo);
        Task<IEnumerable<CargowiseBookingShipment>> GetBookingShipments(CurrentStaff staff,PaginationFilterDto validFilter,BookingFilterDto? bookingFilter);
        IEnumerable<CargowiseBookingShipment> GetBookingShipmentsRefresh();
        IEnumerable<CargowiseBookingShipment> GetBookingShipmentsWithPagination(int skip, int limit);
        IEnumerable<CargowiseBookingShipment> BookingShipmentFilter(List<FilterShipment> filterData, string organization, string role);
        IEnumerable<CargowiseBookingShipment> BookingShipmentFilterSearch(List<FilterShipment> filterData, string search, string organization, string role);
        IEnumerable<CargowiseBookingShipment> BookingShipmentSearch(string search, string organization, string role);
        Task<object> GetMilestoneBookings(CurrentStaff staff, string shipmentId, string companyCode);
        IEnumerable<CargowiseBookingShipment> BookingTest(FilterBooking search, string organization, string role);
        List<CargowiseBookingShipment> BookingShipmentSearchByDataSource(DataSource dataSource);
        CargowiseBookingShipment GetBookingShipmentSearchByDataSource(DataSource dataSource);
        CargowiseBookingShipment UpdateBookingShipment(CargowiseBookingShipment univ);
        Task<int> GetTotalBookingNumber(CurrentStaff staff, PaginationFilterDto? filterDto);
        bool DeleteBooking(string bookId);
        Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter);
        Task<object> GetMilestoneStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter);
        Task<string> GetBookingShipmentDraftPrefixAsync(string draftNo);
    }
}
