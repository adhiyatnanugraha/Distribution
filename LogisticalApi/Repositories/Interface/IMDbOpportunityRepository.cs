using LogisticalApi.Models.Opportunity;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbOpportunityRepository
    {
        IEnumerable<Opportunity> GetOpportunity();
        Opportunity GetOpportunityById(Guid id);
        Opportunity CreateOpportunity(Opportunity opportunity);
        Opportunity UpdateOpportunity(Opportunity opportunity);
        bool DeleteOpportunity(Guid id);
    }
}
