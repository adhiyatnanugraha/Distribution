using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbNativeCountryStateRepository : IMDbNativeCountryStateRepository
    {
        private const string _collectionName = "NativeCountryStates";
        private readonly IMongoCollection<CargowiseNativeCountryState> _cargowiseNativeCountryStateCollection;
        private readonly FilterDefinitionBuilder<CargowiseNativeCountryState> _filterBuilder = Builders<CargowiseNativeCountryState>.Filter;

        public MDbNativeCountryStateRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _cargowiseNativeCountryStateCollection = database.GetCollection<CargowiseNativeCountryState>(_collectionName);
        }
        public CargowiseNativeCountryState CreateNativeCountryState(CargowiseNativeCountryState nativeCountry)
        {
            _cargowiseNativeCountryStateCollection.InsertOne(nativeCountry);
            return GetNativeCountryState(nativeCountry.NativeCountryRefCountryStatesData.PK);
        }
        public CargowiseNativeCountryState CreateOrUpdateNativeCountryState(CargowiseNativeCountryState nativeCountry)
        {
            var filter = _filterBuilder.Eq(item => item.NativeCountryRefCountryStatesData.PK, nativeCountry.NativeCountryRefCountryStatesData.PK);
            var result = _cargowiseNativeCountryStateCollection.Find(filter).SingleOrDefault();
            return result == null ? CreateNativeCountryState(nativeCountry) : result;
        }
        public IList<CargowiseNativeCountryState> GetAllNativeCountryStateByCountryId(Guid nativeCountryId)
        {
            var filter = _filterBuilder.Eq(item => item.CargowiseNativeCountryId, nativeCountryId);
            return _cargowiseNativeCountryStateCollection.Find(filter).ToList();
        }
        public IEnumerable<CargowiseNativeCountryState> GetNativeCountrieStates()
        {
            return _cargowiseNativeCountryStateCollection.Find(new BsonDocument()).ToList();
        }
        public CargowiseNativeCountryState GetNativeCountryState(string pk)
        {
            var filter = _filterBuilder.Eq(item => item.NativeCountryRefCountryStatesData.PK, pk);
            return _cargowiseNativeCountryStateCollection.Find(filter).SingleOrDefault();
        }
    }
}
