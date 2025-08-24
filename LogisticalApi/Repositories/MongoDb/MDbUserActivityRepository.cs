using LogisticalApi.Models;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbUserActivityRepository : IMDbUserActivityRepository
    {
        private const string _collectionName = "UserActivity";
        private readonly IMongoCollection<UserActivity> _userActivityCollection;
        private readonly FilterDefinitionBuilder<UserActivity> _filterBuilder = Builders<UserActivity>.Filter;

        public MDbUserActivityRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _userActivityCollection = database.GetCollection<UserActivity>(_collectionName);
        }
        public UserActivity GetUserActivity(Guid i)
        {
            var filter = _filterBuilder.Eq(c => c.Id, i);
            return _userActivityCollection.Find(filter).FirstOrDefault();
        }

        public IEnumerable<UserActivity> GetGetUserActivityByUsers(Guid i)
        {
            var filter = _filterBuilder.Eq(c => c.UserId, i);
            return _userActivityCollection.Find(filter).SortByDescending((t) => t.Time).ToList();
        }

        public UserActivity CreateUserActivity(UserActivity p)
        {
            _userActivityCollection.InsertOne(p);
            return GetUserActivity(p.Id);
        }
    }
}
