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
    public class MDbIFBNewsRepository : IMDbIFBNewsRepository
    {
        private const string _collectionName = "IFBNews";
        private readonly IMongoCollection<IFBNews> _ifbNewsCollection;
        private readonly FilterDefinitionBuilder<IFBNews> _filterBuilder = Builders<IFBNews>.Filter;
        public MDbIFBNewsRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _ifbNewsCollection = database.GetCollection<IFBNews>(_collectionName);
        }

        public IFBNews GetIfbnewsById(Guid id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            return _ifbNewsCollection.Find(filter).SingleOrDefault();
        }

        public IFBNews CreateIfbnews(IFBNews ifbnews)
        {
            _ifbNewsCollection.InsertOne(ifbnews);
            return GetIfbnewsById(ifbnews.Id);
        }

        public IEnumerable<IFBNews> GetIfbnews(DateTime? date)
        {
            var filter = _filterBuilder.Gt(item => item.news_date, date);
            return _ifbNewsCollection.Find(filter).ToList();
        }

        public async Task<IFBNews> GetIfbnewsByUrlAsync(string url)
        {
            return await _ifbNewsCollection.Find(n => n.url == url).FirstOrDefaultAsync();
        }
    }
}
