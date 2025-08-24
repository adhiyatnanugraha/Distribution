using LogisticalApi.Models;
using LogisticalApi.Models.Inquiry;
using LogisticalApi.Models.Staff;
using System;
using System.Collections.Generic;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbSSERepository
    {
        SSE GetSSEById(Guid id);
        SSE CreateSSE(SSE sse);
        SSE UpdateSSE(SSE sse);
        SSE GetSSE();
        IEnumerable<SSE> GetSSEs();
    }
}
