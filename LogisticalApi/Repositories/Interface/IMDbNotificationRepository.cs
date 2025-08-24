using LogisticalApi.Models;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbNotificationRepository
    {
        Notification GetNotification(Guid i);
        IEnumerable<Notification> GetNotifications(Guid i);
        Notification CreateNotification(Notification p);
        Notification readNotification(Notification n);
        void readNotifications(Guid u);
    }
}
