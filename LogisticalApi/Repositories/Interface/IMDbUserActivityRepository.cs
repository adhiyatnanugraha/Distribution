using LogisticalApi.Models;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbUserActivityRepository
    {
        UserActivity GetUserActivity(Guid i);
        UserActivity CreateUserActivity(UserActivity p);
        IEnumerable<UserActivity> GetGetUserActivityByUsers(Guid i);
    }
}
