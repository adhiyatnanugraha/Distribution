using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.BookingData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbShipInstructionRepository
    {
        CargowiseBookingShipment CreateShipInstruction(CargowiseBookingShipment univ);
        CargowiseBookingShipment GetShipInstruction(Guid id);
        CargowiseBookingShipment GetShipInstructionByDataSourceKey(string key);
        CargowiseBookingShipment GetShipInstructionByJobNo(string jobno);
        CargowiseBookingShipment GetShipInstructionByBookNo(string bookNo);
        Task<string> GetShipInstructionDraftPrefixAsync(string key);
        Task<IEnumerable<CargowiseBookingShipment>> GetShipInstruction(CurrentStaff staff, PaginationFilterDto validFilter,BookingFilterDto? bookingFilter);
        IEnumerable<CargowiseBookingShipment> GetShipInstructionRefresh();
        IEnumerable<CargowiseBookingShipment> GetShipInstructionWithPagination(int skip, int limit);
        IEnumerable<CargowiseBookingShipment> ShipInstructionFilter(List<FilterShipment> filterData, string organization, string role);
        IEnumerable<CargowiseBookingShipment> ShipInstructionFilterSearch(List<FilterShipment> filterData, string search, string organization, string role);
        IEnumerable<CargowiseBookingShipment> ShipInstructionSearch(string search, string organization, string role);
        IEnumerable<CargowiseBookingShipment> BookingTest(FilterBooking search, string organization, string role);
        List<CargowiseBookingShipment> ShipInstructionSearchByDataSource(DataSource dataSource);
        CargowiseBookingShipment GetShipInstructionSearchByDataSource(DataSource dataSource);
        CargowiseBookingShipment UpdateShipInstruction(CargowiseBookingShipment univ);
        Task<int> GetTotalShipInstructionNumber(CurrentStaff staff, PaginationFilterDto? filterDto);
        bool DeleteShipInstruction(string bookId);
        Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter, BookingFilterDto? bookingFilterDto);
        Task<object> GetMilestoneStatusCounts(CurrentStaff staff, DashboardFilterDto dashboardFilter);
        Task<CargowiseBookingShipment> GetShipInstructionByShipperRef(string shipperReference);
    }
}
