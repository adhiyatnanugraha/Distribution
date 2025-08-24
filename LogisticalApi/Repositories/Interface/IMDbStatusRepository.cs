using LogisticalApi.Models;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbStatusRepository
    {
        StatusData CreateStatus(StatusData data);
        bool DeleteStatus(Guid id);
        StatusData GetStatus(Guid id);
        IEnumerable<StatusData> GetStatuses();
        StatusData UpdateStatus(StatusData data);

    }
}
