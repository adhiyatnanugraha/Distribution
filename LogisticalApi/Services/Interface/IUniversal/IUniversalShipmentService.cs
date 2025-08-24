using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;

namespace LogisticalApi.Services.Interface
{
    public interface IUniversalShipmentService
    {
        Task<IEnumerable<LoglinesShipment>> GetUniversalShipments(CurrentStaff staff, PaginationFilterDto? filterDto = null,DashboardFilterDto? dashboardFilter = null, ShipmentFilterDetailDto? shipmentFilterDetail = null);
        LoglinesShipmentDetails GetLogisticalShipment(string shipmentno);
        object RequestShipmentsFromCW(List<string> shipmentNo);
        object RequestShipmentsFromCW(List<string> shipmentNo, string companyCode, string branchCode);

        Task<int> GetTotalShipmentNumber(CurrentStaff staff,DashboardFilterDto? dashboardFilter = null, PaginationFilterDto? filterDto = null);
        List<string> GetAllShipmentNos();
        object GetUniversalShipmentXMLData();
        CargowiseUniversalShipment CreateUniversalShipment(CargowiseUniversalShipment CargowiseUniversalShipment);
        CargowiseUniversalShipment UpdateUniversalShipment(CargowiseUniversalShipment CargowiseUniversalShipment);
        Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, PaginationFilterDto filterCommon, DashboardFilterDto dashboardFilter);
        Task<object> GetMilestoneStatusCounts(DashboardFilterDto dashboardFilter, CurrentStaff staff);
        object GetContainerTransportCount(DashboardFilterDto dashboardFilter);
        Task<object> GetShipmentInvoicePermonth(DashboardFilterDto dashboardFilter, String currencyCode, CurrentStaff staff);
        Task<object> GetOpenInvoice(DashboardFilterDto dashboardFilter, DateTime? overrideRefDate, CurrentStaff staff);
        Task<object> GetShipmentMilestone(CurrentStaff staff, string shipmentId);
        

    }
}
