using LogisticalApi.Models;
using System.Net.Mail;

namespace LogisticalApi.Services.Interface
{
    public interface IWebScrapingService
    {
       Task<List<SSE>> WebScrapeSSEAsync();
        Task<List<IFBNews>> WebScrapeIFBAsync();
    }
}
