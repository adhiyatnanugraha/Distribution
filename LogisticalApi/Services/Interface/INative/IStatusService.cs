using LogisticalApi.Models;

namespace LogisticalApi.Services.Interface.INative
{
    public interface IStatusService
    {
        StatusData CreateStatus(StatusData data);
        bool DeleteStatus(Guid Id);
        IEnumerable<StatusData> GetNativeStaffs();
        StatusData GetStatus(Guid id);
        StatusData UpdateStatus(StatusData data);
    }
}
