using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Services.Interface
{
    public interface INotificationService
    {
        Notification CreateNotification(Notification p);
        Notification readNotification(Guid i);
        void readNotifications(Guid u);
        IEnumerable<Notification> GetNotifications(Guid i);

    }
}
