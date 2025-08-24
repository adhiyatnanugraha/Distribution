using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbNativeUnlocoRepository : IMDbNativeUnlocoRepository
    {
        private const string _collectionName = "NativeUnlocos";
        private readonly IMongoCollection<CargowiseNativeUnloco> _cargowiseNativeUnlocoCollection;
        private readonly FilterDefinitionBuilder<CargowiseNativeUnloco> _filterBuilder = Builders<CargowiseNativeUnloco>.Filter;

        public MDbNativeUnlocoRepository(
            IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _cargowiseNativeUnlocoCollection = database.GetCollection<CargowiseNativeUnloco>(_collectionName);
        }

        public CargowiseNativeUnloco CreateNativeUnloco(CargowiseNativeUnloco nativeUnloco)
        {
            _cargowiseNativeUnlocoCollection.InsertOne(nativeUnloco);
            return GetNativeUnloco(nativeUnloco.NativeUnlocoData.PK);
        }

        public CargowiseNativeUnloco CreateOrUpdateNativeUnloco(CargowiseNativeUnloco nativeUnloco)
        {
            var filter = _filterBuilder.Eq(item => item.NativeUnlocoData.PK, nativeUnloco.NativeUnlocoData.PK);
            var result = _cargowiseNativeUnlocoCollection.Find(filter).SingleOrDefault();
            return result == null ? CreateNativeUnloco(nativeUnloco) : result;
        }

        public CargowiseNativeUnloco GetNativeUnloco(string pk)
        {
            var filter = _filterBuilder.Eq(item => item.NativeUnlocoData.PK, pk);
            return _cargowiseNativeUnlocoCollection.Find(filter).SingleOrDefault();
        }

        public IEnumerable<CargowiseNativeUnloco> GetNativeUnlocos()
        {
            return _cargowiseNativeUnlocoCollection.Find(new BsonDocument()).ToList();
        }
        public IEnumerable<CargowiseNativeUnloco> GetNativeUnlocosSearch(string search)
        {

            var filter = _filterBuilder.Empty;

            if (search == null)
            {
                return _cargowiseNativeUnlocoCollection.Find(new BsonDocument()).ToList();
            }

            // * SEARCH ANY COLUMN IN TABLE

            filter &= _filterBuilder.Regex(item => item.NativeUnlocoData.Code, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.NativeUnlocoData.CountryCode, new BsonRegularExpression(search, "i"));
            filter |= _filterBuilder.Regex(item => item.NativeUnlocoData.PortName, new BsonRegularExpression(search, "i"));

            return _cargowiseNativeUnlocoCollection.Find(filter).ToList();

        }
    }
}
