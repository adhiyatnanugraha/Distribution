using LogisticalApi.Models;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.INative;

namespace LogisticalApi.Services.Native
{
    public class StatusService : IStatusService
    {
        private readonly IMDbStatusRepository _repository;
        
        public StatusService(IMDbStatusRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<StatusData> GetNativeStaffs()
        {
            return _repository.GetStatuses();
        }
        public StatusData GetStatus(Guid id)
        {
            return _repository.GetStatus(id);
        }
        public StatusData CreateStatus(StatusData data)
        {
            return _repository.CreateStatus(data);
        }
        public StatusData UpdateStatus(StatusData data)
        {
            var status = _repository.GetStatus(data.Id);
            status.HEXCODE = data.HEXCODE;
            status.NAME = data.NAME;
            var updatedStaff = _repository.UpdateStatus(status);
            return updatedStaff;
        }
        public bool DeleteStatus(Guid Id)
        {
            return _repository.DeleteStatus(Id);
        }
    }
}
