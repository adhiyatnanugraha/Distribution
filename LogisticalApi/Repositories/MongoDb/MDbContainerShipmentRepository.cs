using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using LogisticalApi.Aggregations;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using Minio;
using MongoDB.Driver;
using System.Reactive;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbContainerShipmentRepository:IMDbContainerShipmentRepository
    {

        private const string _collectionName = "ContainerCollection";
        private readonly IMongoCollection<CargowiseContainerShipment> _containerShipmentCollection;
        private readonly GlobalFilter _globalFilter;
        private readonly FilterDefinitionBuilder<CargowiseContainerShipment> _filterBuilder = Builders<CargowiseContainerShipment>.Filter;

        public MDbContainerShipmentRepository(
            IMongoClient mongoClient,
            IOptions<AppSettings> appSettings,
            GlobalFilter globalFilter
            )
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _containerShipmentCollection = database.GetCollection<CargowiseContainerShipment>(_collectionName);
            _globalFilter = globalFilter;
        }

        public CargowiseContainerShipment CreateContainerShipment(CargowiseContainerShipment containerShipment)
        {
            _containerShipmentCollection.InsertOne(containerShipment);
            return GetContainerShipment(containerShipment.Id);
        }

        public CargowiseContainerShipment GetContainerByContainerNumber(string containerNumber)
        {
            var filter = _filterBuilder.Eq(item => item.DatasourceContainerKey, containerNumber);
            return _containerShipmentCollection.Find(filter).SingleOrDefault();
        }

        public CargowiseContainerShipment GetContainerShipment(Guid id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            return _containerShipmentCollection.Find(filter).SingleOrDefault();
        }

        public CargowiseContainerShipment UpdateContainerShipment(CargowiseContainerShipment containerShipment)
        {
            var filter = _filterBuilder.Eq(existingUniversalShipment => existingUniversalShipment.DatasourceContainerKey, containerShipment.DatasourceContainerKey);
            _containerShipmentCollection.ReplaceOne(filter, containerShipment);
            return GetContainerShipment(containerShipment.Id);
        }
    }
}
