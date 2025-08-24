using LogisticalApi.Models;
using LogisticalApi.Models.Inquiry;
using LogisticalApi.Models.Staff;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbIFBNewsRepository
    {
        IEnumerable<IFBNews> GetIfbnews(DateTime? date);
        IFBNews GetIfbnewsById(Guid id);
        IFBNews CreateIfbnews(IFBNews ifbnews);
        Task<IFBNews> GetIfbnewsByUrlAsync(string title);
    }
}
