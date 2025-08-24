using LogisticalApi.Dtos;
using LogisticalApi.Models.Staff;

namespace LogisticalApi.Services.Interface.IAnalytics
{
    public interface IVolumeService
    {
        Task<object> GetTotalVolumeByTransportMode(CurrentStaff staff, VolumeFilterDto volumeFilter);
        Task<object> GetVolumeByTransportMode(CurrentStaff staff, VolumeFilterDto volumeFilter, string transportMode);

    }
}
