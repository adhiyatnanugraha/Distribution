using CargowiseLibrary.UniversalShipment;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Reactive;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbSSERepository : IMDbSSERepository
    {
        private const string _collectionName = "SSE";
        private readonly IMongoCollection<SSE> _SSECollection;
        private readonly FilterDefinitionBuilder<SSE> _filterBuilder = Builders<SSE>.Filter;
        public MDbSSERepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _SSECollection = database.GetCollection<SSE>(_collectionName);
        }

        public IEnumerable<SSE> GetSSEs()
        {
            return _SSECollection.Find(new BsonDocument()).ToList();
        }

        public SSE GetSSEById(Guid id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            return _SSECollection.Find(filter).SingleOrDefault();
        }

        public SSE GetSSE()
        {
            return _SSECollection.Find(new BsonDocument()).SingleOrDefault();
        }

        public SSE CreateSSE(SSE sse)
        {
            _SSECollection.InsertOne(sse);
            return GetSSEById(sse.Id);
        }

        public SSE UpdateSSE(SSE sse)
        {
            var filter = _filterBuilder.Eq(item => item.Id, sse.Id);
            _SSECollection.ReplaceOne(filter, sse);
            return GetSSEById(sse.Id);
        }
    }
}
