using LogisticalApi.Helpers;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;

namespace LogisticalApi.Services
{
    public class UserActivityService : IUserActivityService
    {
        private readonly IMDbUserActivityRepository _poHistoryRepository;
        private readonly CurrentStaffHelper _currentStaffHelper;

        public UserActivityService(
            IMDbUserActivityRepository repository
            , CurrentStaffHelper currentStaffHelper)
        {
            _poHistoryRepository = repository;
            _currentStaffHelper = currentStaffHelper;
        }
        public UserActivity CreateUserActivityForUser(string module, string action, string description, CargowiseNativeStaff u)
        {
            var userActivity = new UserActivity();
            userActivity.Id = new Guid();
            userActivity.UserId = u.Id;
            userActivity.FullName = u?.FullName ?? "";
            userActivity.Time = DateTime.UtcNow;
            userActivity.Module = module;
            userActivity.Action = action;
            userActivity.Description = description;
            return _poHistoryRepository.CreateUserActivity(userActivity);
        }

        public UserActivity CreateUserActivityForCurrentUser(string module, string action, string description)
        {
            var currentStuff = _currentStaffHelper.GetCurrentUser();

            var userActivity = new UserActivity();
            userActivity.Id = new Guid();
            userActivity.UserId = currentStuff.Id;
            userActivity.FullName = currentStuff.FullName ?? "";
            userActivity.Time = DateTime.UtcNow;
            userActivity.Module = module;
            userActivity.Action = action;
            userActivity.Description = description;
            return _poHistoryRepository.CreateUserActivity(userActivity);
        }

        public UserActivity CreateUserActivity(UserActivity i)
        {
            return _poHistoryRepository.CreateUserActivity(i);
        }
      
        public IEnumerable<UserActivity> GetGetUserActivityByUsers(Guid i)
        {
            return _poHistoryRepository.GetGetUserActivityByUsers(i);
        }

        public UserActivity GetUserActivity(Guid id)
        {
            return _poHistoryRepository.GetUserActivity(id);
        }
    }
}
