using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbNativeCountryRepository : IMDbNativeCountryRepository
    {
        private const string _collectionName = "NativeCountries";

        private readonly IMongoCollection<CargowiseNativeCountry> _cargowiseNativeCountryCollection;
        private readonly FilterDefinitionBuilder<CargowiseNativeCountry> _filterBuilder = Builders<CargowiseNativeCountry>.Filter;
        public MDbNativeCountryRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _cargowiseNativeCountryCollection = database.GetCollection<CargowiseNativeCountry>(_collectionName);
        }

        public CargowiseNativeCountry CreateNativeCountry(CargowiseNativeCountry nativeCountry)
        {
            _cargowiseNativeCountryCollection.InsertOne(nativeCountry);
            return GetNativeCountry(nativeCountry.NativeCountryData.PK);
        }

        public CargowiseNativeCountry CreateOrUpdateNativeCountry(CargowiseNativeCountry nativeCountry)
        {
            var filter = _filterBuilder.Eq(item => item.NativeCountryData.PK, nativeCountry.NativeCountryData.PK);
            var result = _cargowiseNativeCountryCollection.Find(filter).SingleOrDefault();
            return result == null ? CreateNativeCountry(nativeCountry) : result;
        }

        public IEnumerable<CargowiseNativeCountry> GetNativeCountries()
        {
            return _cargowiseNativeCountryCollection.Find(new BsonDocument()).ToList();
        }

        public CargowiseNativeCountry GetNativeCountry(string pk)
        {
            var filter = _filterBuilder.Eq(item => item.NativeCountryData.PK, pk);
            return _cargowiseNativeCountryCollection.Find(filter).SingleOrDefault();
        }

        public CargowiseNativeCountry GetNativeCountryByCode(string code)
        {
            var filter = _filterBuilder.Eq(item => item.NativeCountryData.Code, code);
            return _cargowiseNativeCountryCollection.Find(filter).SingleOrDefault();
        }
    }
}
