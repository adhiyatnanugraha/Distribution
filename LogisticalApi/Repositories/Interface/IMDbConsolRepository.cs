using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Repositories.MongoDb;
using System;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbConsolRepository
    {
        CargowiseUniversalShipment GetConsol(Guid id);
        CargowiseUniversalShipment CreateConsol(CargowiseUniversalShipment CargowiseUniversalShipment);
        CargowiseUniversalShipment UpdateConsol(CargowiseUniversalShipment CargowiseUniversalShipment);
        CargowiseUniversalShipment GetConsolByConsolNo(string consolNo);
        CargowiseUniversalShipment GetConsolByConsolNoAndEventBranch(string consolNo, string eventBranchCode);
        UNLOCO GetEventBranchByConsolNo(string consolNo);
        Task<IEnumerable<ConsolContainer>> GetCcs(PaginationFilterDto filter, ContainerFilterDto container);
        int GetCcTotal(PaginationFilterDto filter, ContainerFilterDto container);
        Dictionary<string, int> GetCcStats(PaginationFilterDto filter, ContainerFilterDto container);
    }
}
