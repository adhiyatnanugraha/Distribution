using System.Collections.Generic;
using LogisticalApi.Models;

namespace LogisticalApi.Services.Interface
{
    public interface IMasterDataService
    {
        IEnumerable<MasterData> GetMasterData(string type);
    }
}
