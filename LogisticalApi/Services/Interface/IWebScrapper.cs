using LogisticalApi.Models.ShipmentDetails;

namespace LogisticalApi.Services.Interface
{
    public interface IWebScrapper
    {
        string GetData(string url);
    }
}
