using LogisticalApi.Models;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbNotificationRepository : IMDbNotificationRepository
    {
        private const string _collectionName = "Notification";
        private readonly IMongoCollection<Notification> _notificationCollection;
        private readonly FilterDefinitionBuilder<Notification> _filterBuilder = Builders<Notification>.Filter;

        public MDbNotificationRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _notificationCollection = database.GetCollection<Notification>(_collectionName);
        }
        public Notification GetNotification(Guid i)
        {
            var filter = _filterBuilder.Eq(c => c.Id, i);
            return _notificationCollection.Find(filter).FirstOrDefault();
        }

        public IEnumerable<Notification> GetNotifications(Guid i)
        {
            var filter = _filterBuilder.Eq(c => c.UserId, i);
            return _notificationCollection.Find(filter).ToList();
        }

        public Notification CreateNotification(Notification p)
        {
            _notificationCollection.InsertOne(p);
            return GetNotification(p.Id);
        }

        public Notification readNotification(Notification n)
        {
            var filter = _filterBuilder.Eq(i => i.Id, n.Id);
            _notificationCollection.ReplaceOne(filter, n);

            return GetNotification(n.Id);
        }

        public void readNotifications(Guid u)
        {
            var filter = _filterBuilder.Eq("UserId", u);
            var update = Builders<Notification>.Update.Set("IsRead", true);
            _notificationCollection.UpdateMany(filter, update);
        }
    }
}
