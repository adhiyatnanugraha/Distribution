using LogisticalApi.Models.Settings;
using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbReferenceNumberRepository : IMDbReferenceNumberRepository
    {
        private const string _collectionName = "ReferenceNumber";
        private readonly IMongoCollection<ReferenceNumber> _referenceNumber;
        private readonly FilterDefinitionBuilder<ReferenceNumber> _filterBuilder = Builders<ReferenceNumber>.Filter;
        public MDbReferenceNumberRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase mongoDatabase = mongoClient.GetDatabase(appSettings.Value.DbName);
            _referenceNumber = mongoDatabase.GetCollection<ReferenceNumber>(_collectionName);
        }

        public IEnumerable<ReferenceNumber> GetOneById(string ShipmentNo)
        {
            var filterShipmentNo = _filterBuilder.Eq(item => item.ShipmentNo, ShipmentNo);
            return _referenceNumber.Find(filterShipmentNo).ToList();

        }
        public IEnumerable<ReferenceNumber> CreateOne(ReferenceNumber referenceInput)
        {
            _referenceNumber.InsertOne(referenceInput);
            return this.GetOneById(referenceInput.ShipmentNo);
        }
        public ReferenceNumber DeleteAndCreateOneToDb(ReferenceNumber referenceInput)
        {
            var filterJobNo = _filterBuilder.Eq(num => num.ShipmentNo, referenceInput.ShipmentNo);
            var filtered = _referenceNumber.Find(filterJobNo);

            if (filtered != null)
            {
                _referenceNumber.DeleteMany(filterJobNo);
                _referenceNumber.InsertOne(referenceInput);
                return filtered.SingleOrDefault();

            }
            else
            {
                _referenceNumber.InsertOne(referenceInput);
                return filtered.SingleOrDefault();

            }

        }
    }
}
