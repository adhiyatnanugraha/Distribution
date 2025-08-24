using LogisticalApi.Models;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbStatusRepository : IMDbStatusRepository
    {
        private const string _collectionName = "StatusShipment";
        private readonly IMongoCollection<StatusData> _StatusDataCollection;
        private readonly FilterDefinitionBuilder<StatusData> _filterBuilder = Builders<StatusData>.Filter;
        public MDbStatusRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _StatusDataCollection = database.GetCollection<StatusData>(_collectionName);
        }

        public IEnumerable<StatusData> GetStatuses()
        {
            return _StatusDataCollection.Find(new BsonDocument()).ToList();
        }
        public StatusData GetStatus(Guid id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            return _StatusDataCollection.Find(filter).SingleOrDefault();
        }
        public StatusData CreateStatus(StatusData data)
        {
            _StatusDataCollection.InsertOne(data);
            return GetStatus(data.Id);
        }
        public StatusData UpdateStatus(StatusData data)
        {
            var filter = _filterBuilder.Eq(item => item.Id, data.Id);
            _StatusDataCollection.ReplaceOne(filter, data);
            return GetStatus(data.Id);
        }
        public bool DeleteStatus(Guid id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            _StatusDataCollection.DeleteOne(filter);
            return true;

        }
    }
}
