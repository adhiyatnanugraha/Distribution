using LogisticalApi.Models.Settings;
using LogisticalApi.Models;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using LogisticalApi.Models.ShipmentDetails;
using CargowiseLibrary.UniversalShipment;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbFileUploadRepository : IMDbFileUploadRepository
    {
        private const string _collectionName = "EDocumentation";
        private readonly IMongoCollection<EDocumentation> _EDocumentation;
        private readonly FilterDefinitionBuilder<EDocumentation> _filterBuilder = Builders<EDocumentation>.Filter;
        public MDbFileUploadRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _EDocumentation = database.GetCollection<EDocumentation>(_collectionName);
        }
        public EDocumentation GetAllEDocsInfo()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<EDocumentation> GetEDocForShipment(string shipmentNo)
        {
            var filter = _filterBuilder.Eq(file => file.ShipmentNo, shipmentNo);
            return _EDocumentation.Find(filter).ToList();
        }

        public EDocumentation GetEDocumentation(string id)
        {
            throw new NotImplementedException();
        }

        public EDocumentation GetEDocumentationByFileName(string fileName)
        {
            string[] parts = fileName.Split('/');
            string shipment = null;
            string objectName = null;
            if (parts.Length == 2)
            {
                shipment = parts[0];
                objectName = parts[1];
            }

            var filter = _filterBuilder.Where(file => file.ShipmentNo == shipment && file.FileName == objectName);
            var result = _EDocumentation.Find(filter).FirstOrDefault(); 

            return result; 
        }


        public EDocumentation SaveFileInfoToDb(EDocumentation edocumentation)
        {
            _EDocumentation.InsertOne(edocumentation);
            var filter = _filterBuilder.Eq(file => file.Id, edocumentation.Id);
            return _EDocumentation.Find(filter).FirstOrDefault();
        }

        public bool DeleteEDocumentation(string id)
        {
            Guid guid = Guid.Parse(id);
            var filter = _filterBuilder.Eq(file => file.Id, guid);
            var result = _EDocumentation.DeleteOne(filter);
            if (result.DeletedCount == 0) return false;

            return true;
        }
    }
}
