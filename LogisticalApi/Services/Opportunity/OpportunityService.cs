using System;
using LogisticalApi.Repositories.Interface;
using System.Collections.Generic;
using LogisticalApi.Models.Opportunity;
using LogisticalApi.Services.Interface.IOpportunity;

namespace LogisticalApi.Services.OpportunityService
{
    public class OpportunityService : IOpportunityService
    {
        private readonly IMDbOpportunityRepository repository;

        public OpportunityService(IMDbOpportunityRepository repository)
        {
            this.repository = repository;
        }

        public IEnumerable<Opportunity> GetOpportunity()
        {
            return repository.GetOpportunity();
        }

        public Opportunity GetOpportunityById(Guid id)
        {
          	return repository.GetOpportunityById(id);
        }

        public Opportunity CreateOpportunity(Opportunity opportunity)
        {
            return repository.CreateOpportunity(opportunity);
        }

        public Opportunity UpdateOpportunity(Opportunity item)
        {
            return repository.UpdateOpportunity(item);
        }

        public bool DeleteOpportunity(Guid Id)
        {
            return repository.DeleteOpportunity(Id);
        }
  }
}
