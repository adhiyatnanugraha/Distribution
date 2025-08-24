using LogisticalApi.Models.Settings;
using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbOrderDetailsRepository : IMDbOrderDetailsRepository
    {
        private const string _collectionName = "OrderDetails";
        private readonly IMongoCollection<OrderDetail> _productLines;
        private readonly FilterDefinitionBuilder<OrderDetail> _filterBuilder = Builders<OrderDetail>.Filter;

        public MDbOrderDetailsRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _productLines = database.GetCollection<OrderDetail>(_collectionName);
        }
        public IEnumerable<OrderDetail> GetOneByShipmentId(string ShipmentNo)
        {
            var filterShipmentNo = _filterBuilder.Eq(item => item.ShipmentNo, ShipmentNo);
            return _productLines.Find(filterShipmentNo).ToList();

        }
        public IEnumerable<OrderDetail> CreateOne(OrderDetail orderDetail)
        {
            _productLines.InsertOne(orderDetail);
            return this.GetOneByShipmentId(orderDetail.ShipmentNo);
        }
        public OrderDetail CreateAndUpdateOneOnDB(OrderDetail orderDetail)
        {
            var filterJobNo = _filterBuilder.Eq(num => num.ShipmentNo, orderDetail.ShipmentNo);
            var filtered = _productLines.Find(filterJobNo);

            if (filtered != null)
            {
                _productLines.DeleteMany(filterJobNo);
                _productLines.InsertOne(orderDetail);
                return filtered.FirstOrDefault();
            }
            else
            {
                _productLines.InsertOne(orderDetail);
                return filtered.FirstOrDefault();
            }
        }
    }
}
