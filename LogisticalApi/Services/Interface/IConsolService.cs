using LogisticalApi.Dtos;
using LogisticalApi.Dtos.ContainerData;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Repositories.MongoDb;

namespace LogisticalApi.Services.Interface
{
    public interface IConsolService
    {
        List<LoglinesContainer> GetConsols(PaginationFilterDto paginationFilter, ContainerFilterSummaryDto? summaryFilter);
        LoglinesContainerDetails GetContainerByNumber(string containerNumber);
        IEnumerable<dynamic> GetStatusCounts(PaginationFilterDto? paginationFilter = null);
        object GetConsolXMLData();
        object RequestConsolFromCW(List<string> consolList);
        Task<IEnumerable<ConsolContainer>> GetCcs(PaginationFilterDto filter, ContainerFilterDto container);
        int GetCcTotal(PaginationFilterDto filter, ContainerFilterDto container);
        Dictionary<string, int> GetCcStats(PaginationFilterDto filter, ContainerFilterDto container);
    }
}
