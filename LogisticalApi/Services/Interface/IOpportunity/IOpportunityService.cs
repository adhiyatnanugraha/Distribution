using System;
using System.Collections.Generic;
using LogisticalApi.Models.Opportunity;

namespace LogisticalApi.Services.Interface.IOpportunity
{
    public interface IOpportunityService
    {
        IEnumerable<Opportunity> GetOpportunity();
        Opportunity GetOpportunityById(Guid id);
        Opportunity CreateOpportunity(Opportunity item);
        Opportunity UpdateOpportunity(Opportunity item);
        bool DeleteOpportunity(Guid Id);
    }
}
