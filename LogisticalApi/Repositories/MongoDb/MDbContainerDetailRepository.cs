using LogisticalApi.Models.Settings;
using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Models.Staff;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbContainerDetailRepository : IMDbContainerDetailRepository
    {
        private const string _collectionName = "ContainerShipments";
        private readonly IMongoCollection<ContainerShipmentDetail> _cargowiseContainerCollection;
        private readonly FilterDefinitionBuilder<ContainerShipmentDetail> _filterBuilder = Builders<ContainerShipmentDetail>.Filter;

        public MDbContainerDetailRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _cargowiseContainerCollection = database.GetCollection<ContainerShipmentDetail>(_collectionName);
        }
        public IEnumerable<ContainerShipmentDetail> GetContainerById(string ShipmentNo)
        {
            var filterShipmentNo = _filterBuilder.Eq(item => item.ShipmentNo, ShipmentNo);
            return _cargowiseContainerCollection.Find(filterShipmentNo).ToList();
        }

        public ContainerShipmentDetail CreateContainerShipment(ContainerShipmentDetail containerShipmentDetail)
        {
            var filterJobNo = _filterBuilder.Eq(num => num.ShipmentNo, containerShipmentDetail.ShipmentNo);
            var filtered = _cargowiseContainerCollection.Find(filterJobNo);

            if (filtered != null)
            {
                _cargowiseContainerCollection.DeleteMany(filterJobNo);
                _cargowiseContainerCollection.InsertOne(containerShipmentDetail);
                return filtered.FirstOrDefault();

            }
            else
            {
                _cargowiseContainerCollection.InsertOne(containerShipmentDetail);
                return filtered.FirstOrDefault();

            }

        }
    }
}
