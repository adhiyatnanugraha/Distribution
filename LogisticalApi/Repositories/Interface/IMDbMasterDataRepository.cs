using LogisticalApi.Models;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbMasterDataRepository
    {
        IEnumerable<MasterData> GetMasterData(string type);
    }
}
