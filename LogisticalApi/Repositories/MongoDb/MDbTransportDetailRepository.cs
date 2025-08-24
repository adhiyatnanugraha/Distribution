using LogisticalApi.Models.Settings;
using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbTransportDetailRepository : IMDbTransportDetailRepository
    {
        private const string _collectionName = "TransportDetails";
        private readonly IMongoCollection<TransportDetail> _transportDetail;
        private readonly FilterDefinitionBuilder<TransportDetail> _filterBuilder = Builders<TransportDetail>.Filter;
        public MDbTransportDetailRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _transportDetail = database.GetCollection<TransportDetail>(_collectionName);
        }

        public TransportDetail GetAllTransportByShipmentId(string ShipmentNo)
        {
            var filterShipmentNo = _filterBuilder.Eq(item => item.ShipmentNo, ShipmentNo);
            return _transportDetail.Find(filterShipmentNo).FirstOrDefault();
        }

        public TransportDetail CreateTransportDetail(TransportDetail transportDetails)
        {
            _transportDetail.InsertOne(transportDetails);
            return CreateTransportDetail(transportDetails);
        }
        public TransportDetail CreateAndUpdateTransportDetailOnDB(TransportDetail transportDetails)
        {
            var filterJobNo = _filterBuilder.Eq(num => num.ShipmentNo, transportDetails.ShipmentNo);
            var filtered = _transportDetail.Find(filterJobNo);

            if (filtered != null)
            {
                _transportDetail.DeleteMany(filterJobNo);
                _transportDetail.InsertOne(transportDetails);
                return filtered.SingleOrDefault();

            }
            else
            {
                _transportDetail.InsertOne(transportDetails);
                return filtered.SingleOrDefault();
            }
        }
    }
}
