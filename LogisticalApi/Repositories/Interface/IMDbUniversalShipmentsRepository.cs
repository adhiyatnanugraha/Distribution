using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.ContainerData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Staff;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbUniversalShipmentsRepository
    {
        Task<IEnumerable<CargowiseUniversalShipment>> GetUniversalShipments(CurrentStaff staff, PaginationFilterDto? filter, DashboardFilterDto dashboardFilter = null, ShipmentFilterDetailDto? shipmentFilterDetail = null);
        CargowiseUniversalShipment GetUniversalShipmentByShipmentNo(string shipmentNo);
        CargowiseUniversalShipment GetUniversalShipmentByShipmentNoAndEventBranch(string shipmentNo, string eventBranchCode);
        UNLOCO GetEventBranchByShipmentNo(string shipmentNo);
        CargowiseUniversalShipment CreateUniversalShipment(CargowiseUniversalShipment CargowiseUniversalShipment);
        CargowiseUniversalShipment UpdateUniversalShipment(CargowiseUniversalShipment CargowiseUniversalShipment);
        IEnumerable<CargowiseUniversalShipment> GetContainers(PaginationFilterDto paginationFilter, ContainerFilterSummaryDto? summaryFilter);
        CargowiseUniversalShipment GetShipmentByContainerNumber(string containerNumber);
        IEnumerable<dynamic> GetStatusCountByTransportMode(PaginationFilterDto? paginationFilter);
        Task<int> GetTotalShipmentNumber(CurrentStaff staff, DashboardFilterDto? dashboardFilter, PaginationFilterDto? filterDto);
        List<string> GetAllShipmentNos();
        Task<Dictionary<string, int>> GetStatusCounts(CurrentStaff staff, PaginationFilterDto filterCommon, DashboardFilterDto dashboardFilter);
        Task<object> GetMilestoneStatusCounts(DashboardFilterDto dashboardFilter, CurrentStaff staff);
        Task<object> GetShipmentInvoicePermonth(DashboardFilterDto dashboardFilter, String currencyCode, CurrentStaff staff);
        Task<object> GetOpenInvoice(DashboardFilterDto dashboardFilter, DateTime? overrideRefDate, CurrentStaff staff);
        object GetCountContainerTransportMode(DashboardFilterDto dashboardFilter);
        Task<object> GetMilestoneShipments(CurrentStaff staff, string shipmentId, string companyCode);
        Task<object> GetTotalVolumeByTransportMode(CurrentStaff staff, VolumeFilterDto volumeFilter);
        Task<object> GetVolumeByTransportMode(VolumeFilterDto volumeFilter, string transportMode, CurrentStaff staff);
        Task<object> GetShipmentPerformanceStatus(PerformanceFilterDto performanceFilter);
        Task<object> GetMonthlyDelayedShipment(PerformanceFilterDto performanceFilter);
        Task<object> GetPortsGroup(PerformanceFilterDto performanceFilter);
        Task<object> GetRoutesGroup(PerformanceFilterDto performanceFilter);
        Task<object> GetTotalShipmentTransitTime(PerformanceFilterDto performanceFilter);
        Task<object> GetShipmentTransitTimeByPorts(PerformanceFilterDto performanceFilter);
        Task<object> GetShipmentTransitTimeByRoutes(PerformanceFilterDto performanceFilter);
        Task<object> GetShipmentTransitRecordedByModes(PerformanceFilterDto performanceFilter);
        Task<object> GetTotalCostByModes(PerformanceFilterDto performanceFilter, string currency);
        Task<object> GetMonthlyTotalCost(PerformanceFilterDto performanceFilter, string currency);
        Task<object> GetPortCharges(PerformanceFilterDto performanceFilter, string currency);
        Task<object> GetTotalCostByPort(PerformanceFilterDto performanceFilter, string currency);
        Task<object> GetTotalCostByRoute(PerformanceFilterDto performanceFilter, string currency);
        Task<object> GetPortRouteCountDayRange(PerformanceFilterDto performanceFilter);
        Task<object> GetTransitTimeRouteGroup(PerformanceFilterDto performanceFilter);
        Task<List<object>> GetAllContainers();



        ////
        ///
        Task<object> GetRelatedKeyFigure(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end);
        Task<object> GetRelatedKeyFigure(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        Task<List<CustomerCTDTO>> GetCustomer(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currency);
        Task<List<BranchCTDTO>> GetBranch(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currency);
        Task<List<AgentCTDTO>> GetAgent(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currency);
        Task<CustomerHistoryDevelopmentDto> GetCustHistoryDev(ControlTowerFilterDto? controlTowerFilter, DateType dateType,
        string countryCode, string start, string end, string companyName, string currency);
        Task<BranchHistoryDevelopmentDto> GetBranchHistoryDev(ControlTowerFilterDto? controlTowerFilter, DateType dateType,
        string countryCode, string start, string end, string branchName, string currency);
        Task<AgentHistoryDevelopmentDto> GetAgentHistoryDev(ControlTowerFilterDto? controlTowerFilter, DateType dateType,
        string countryCode, string start, string end, string agentName, string currency);
        Task<OverviewSplitHistoryControlTowerDto> GetAgentHistorySplit(ControlTowerFilterDto? controlTowerFilter, DateType dateType,
        string countryCode, string start, string end, string agentName, string currency);




        Task<List<CountryCTDTO>> GetCountry(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end);
        Task<List<PortCTDTO>> GetPort(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end);
        Task<List<LaneCTDTO>> GetLane(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end);
        Task<HistoryDevelopmentDto> GetCountriesHistoryDev(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryName, string start, string end, string countryCode, string currencyCode);
        Task<HistoryDevelopmentDto> GetPortHistoryDev(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string portName, string start, string end, string countryCode, string currencyCode);
        Task<HistoryDevelopmentDto> GetLaneHistoryDev(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string laneName, string start, string end, string countryCode, string currencyCode);
        Task<TradeLanesCarrierDto> GetTradeLanesCarrier(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string countryCode, string currencyCode);
        Task<OverviewSplitHistoryControlTowerDto> GetBranchHistorySplit(ControlTowerFilterDto? controlTowerFilter, DateType dateType,
        string start, string end, string branchName, string countryCode, string currency);
        Task<OverviewSplitHistoryControlTowerDto> GetCustHistorySplit(ControlTowerFilterDto? controlTowerFilter, DateType dateType,
        string start, string end, string custName, string countryCode, string currency);

        Task<HistorySplitDto> GetTradeLanesHistorySplitByCountry(ControlTowerFilterDto? controlTowerFilter,
            DateType dateType, string countryName, string countryCode, string currencyCode, string start, string end
        );
        Task<HistorySplitDto> GetTradeLanesHistorySplitByPort(ControlTowerFilterDto? controlTowerFilter,
            DateType dateType, string portName, string countryCode, string currencyCode, string start, string end
        );
        Task<HistorySplitDto> GetTradeLanesHistorySplitByLanes(ControlTowerFilterDto? controlTowerFilter,
            DateType dateType, string regionName, string countryCode, string currencyCode, string start, string end
        );
        Task<OverallCustomer> GetCTCustomerOverallValue(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string currencyCode, string countryCode);
        Task<TradeLanesRegionDto> GetTradeLanesRegion(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string currencyCode, string start, string end);
        Task<TradeLanesRegionDto> GetTradeLanesRegion(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        
        Task<List<SalesCTDTO>> GetSales(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currencyCode);
        Task<List<SalesCTDTO>> GetSales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        Task<List<SalesCTDTO>> GetSalesOrg(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currencyCode);
        Task<HistoryDevelopmentDto> GetSalesHistoryDev(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string salesStaffName, string start, string end, string countryCode, string currencyCode);
        Task<HistoryDevelopmentDto> GetSalesHistoryDev(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string salesStaffName, string countryCode, string currencyCode);
        Task<HistoryDevelopmentDto> GetSalesOrgHistoryDev(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string salesOrgName, string start, string end, string countryCode, string currencyCode);
        Task<OverallSalesDto> GetOverallSales(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currencyCode);
        Task<OverallSalesDto> GetOverallSales(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string countryCode, string currencyCode);
        Task<OverallSalesDto> GetOverallSalesOrg(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string countryCode, string start, string end, string currencyCode);
        Task<HistorySplitDto> GetHistorySplitBySalesStaff(ControlTowerFilterDto? controlTowerFilter,
        DateType dateType, string salesStaffName, string countryCode, string start, string end, string currencyCode);
        Task<HistorySplitDto> GetHistorySplitBySalesStaff(ControlTowerFilterDto? controlTowerFilter,
        PerformanceFilterDto performanceFilter, string salesStaffName, string countryCode, string currencyCode);
        Task<HistorySplitDto> GetHistorySplitBySalesOrg(ControlTowerFilterDto? controlTowerFilter,
   DateType dateType, string salesOrgName, string countryCode, string start, string end, string currencyCode);
        Task<OrgHistorySplitDto> GetCTCustomerOrgHistorySplit(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string companyName, string countryCode, string currencyCode);
        Task<FinanceOutstandingDto> GetCTFinanceOutstandingInvoices(ControlTowerFilterDto? controlTowerFilter, DateType dateType, string start, string end, string dateDource, string countryCode, string currencyCode);
        Task<OrgHistoryDevelopmentDto> GetCTCustomerOrgHistoryValue(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string companyName, string country, string currency);
        Task<OrgHistorySplitDto> GetCTCustomerOrgHistorySplit(ControlTowerFilterDto? controlTowerFilter, PerformanceFilterDto performanceFilter, string companyName, string countryCode, string currencyCode);
    }
}
