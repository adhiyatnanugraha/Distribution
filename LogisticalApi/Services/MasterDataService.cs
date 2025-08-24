using LogisticalApi.Models;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Services
{
    public class MasterDataService : IMasterDataService
    {
        
        private readonly IMDbMasterDataRepository repository;

        public MasterDataService(IMDbMasterDataRepository repository)
        {
            this.repository = repository;
        }

        
        public IEnumerable<MasterData> GetMasterData(string type)
        {
            return repository.GetMasterData(type);
        }
  }
}
