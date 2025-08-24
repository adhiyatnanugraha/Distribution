using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbNativeVesselRepository : IMDbNativeVesselRepository
    {
        private const string _collectionName = "NativeVessels";
        private readonly IMongoCollection<CargowiseNativeVessel> _cargowiseNativeVesselCollection;
        private readonly FilterDefinitionBuilder<CargowiseNativeVessel> _filterBuilder = Builders<CargowiseNativeVessel>.Filter;
        public MDbNativeVesselRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _cargowiseNativeVesselCollection = database.GetCollection<CargowiseNativeVessel>(_collectionName);
        }

        public CargowiseNativeVessel CreateOrUpdateNativeVessel(CargowiseNativeVessel nativeVessel)
        {
            var filter = _filterBuilder.Eq(item => item.NativeVesselData.PK, nativeVessel.NativeVesselData.PK);
            var result = _cargowiseNativeVesselCollection.Find(filter).SingleOrDefault();
            return result == null ? CreateNativeVessel(nativeVessel) : result;
        }

        public CargowiseNativeVessel CreateNativeVessel(CargowiseNativeVessel nativeVessel)
        {
            _cargowiseNativeVesselCollection.InsertOne(nativeVessel);
            return GetNativeVessel(nativeVessel.NativeVesselData.PK);
        }

        public CargowiseNativeVessel GetNativeVessel(string pk)
        {
            var filter = _filterBuilder.Eq(item => item.NativeVesselData.PK, pk);
            return _cargowiseNativeVesselCollection.Find(filter).SingleOrDefault();
        }

        public IEnumerable<CargowiseNativeVessel> GetNativeVessels()
        {
            return _cargowiseNativeVesselCollection.Find(new BsonDocument()).ToList();
        }

        public IEnumerable<CargowiseNativeVessel> GetNativeVesselsSearch(string search)
        {

            var filter = _filterBuilder.Empty;

            if (search == null)
            {
                return _cargowiseNativeVesselCollection.Find(new BsonDocument()).ToList();
            }

            // * SEARCH ANY COLUMN IN TABLE

            filter &= _filterBuilder.Regex(item => item.NativeVesselData.Code, new BsonRegularExpression(search, "i"));

            return _cargowiseNativeVesselCollection.Find(filter).ToList();

        }
    }
}
