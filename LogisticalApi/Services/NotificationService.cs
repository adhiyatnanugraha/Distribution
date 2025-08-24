using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services.Interface.INative;
using System.Runtime.ConstrainedExecution;

namespace LogisticalApi.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IMDbNotificationRepository _notificationRepository;
        private readonly INativeStaffService _staffService;
        private readonly IMailgunService _mailgunService;

        public NotificationService(
            IMDbNotificationRepository repository
            , INativeStaffService staffService,
            IMailgunService mailgunService)
        {
            _notificationRepository = repository;
            _staffService = staffService;
            _mailgunService = mailgunService;
        }

        public Notification readNotification(Guid i)
        {
            var notification = _notificationRepository.GetNotification(i);
            notification.IsRead = true;
            return _notificationRepository.readNotification(notification);
        }

        public void readNotifications(Guid i)
        {
            _notificationRepository.readNotifications(i);
        }

        public Notification CreateNotification(Notification i)
        {
            return _notificationRepository.CreateNotification(i);
        }
        public IEnumerable<Notification> GetNotifications(Guid i)
        {
            return _notificationRepository.GetNotifications(i);
        }
    }
}
