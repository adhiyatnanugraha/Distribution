using LogisticalApi.Dtos;
using LogisticalApi.Models.Staff;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.IAnalytics;

namespace LogisticalApi.Services.Analytics
{
    public class VolumeService : IVolumeService
    {
        private readonly IMDbUniversalShipmentsRepository _mdbUniversalShipmentsRepository;
        public VolumeService(IMDbUniversalShipmentsRepository mdbUniversalShipmentsRepository)
        {
            _mdbUniversalShipmentsRepository = mdbUniversalShipmentsRepository;
        }

        public async Task<object> GetTotalVolumeByTransportMode(CurrentStaff staff, VolumeFilterDto volumeFilter)
        {
            return await _mdbUniversalShipmentsRepository.GetTotalVolumeByTransportMode(staff, volumeFilter);
        }

        public async Task<object> GetVolumeByTransportMode(CurrentStaff staff, VolumeFilterDto volumeFilter, string transportMode)
        {   
            return await _mdbUniversalShipmentsRepository.GetVolumeByTransportMode(volumeFilter,transportMode, staff);
        }
    }
}
