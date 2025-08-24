using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Services.Interface
{
    public interface IUserActivityService
    {
        UserActivity CreateUserActivity(UserActivity i);
        IEnumerable<UserActivity> GetGetUserActivityByUsers(Guid i);
        UserActivity GetUserActivity(Guid id);
        UserActivity CreateUserActivityForCurrentUser(string module, string action, string description);
        UserActivity CreateUserActivityForUser(string module, string action, string description, CargowiseNativeStaff u);
    }
}
