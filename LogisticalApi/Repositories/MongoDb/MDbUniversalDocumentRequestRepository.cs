using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbUniversalDocumentRequestRepository : IMDbUniversalDocumentRequestRepository
    {
        private const string _collectionName = "UniversalDocument";
        private readonly IMongoCollection<CargowiseUniversalDocumentRequest> _universalDocumentRequestCollection;
        private readonly FilterDefinitionBuilder<CargowiseUniversalDocumentRequest> _filterBuilder = Builders<CargowiseUniversalDocumentRequest>.Filter;
        public MDbUniversalDocumentRequestRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _universalDocumentRequestCollection = database.GetCollection<CargowiseUniversalDocumentRequest>(_collectionName);
        }
        public CargowiseUniversalDocumentRequest CreateUniversalDocumentRequest(CargowiseUniversalDocumentRequest univ)
        {
            _universalDocumentRequestCollection.InsertOne(univ);
            return GetUniversalDocumentRequest(univ.Id);
        }

        public CargowiseUniversalDocumentRequest GetUniversalDocumentRequestByCustomDeclarationKeyAndFileName(string key, string fileName)
        {
            var filterKey = _filterBuilder.Eq(item => item.DataSourceCustomDeclarationKey, key);
            var filterFilename = _filterBuilder.Eq(item => item.AttachedDocument.FileName, fileName);
            var filter = _filterBuilder.And(filterKey, filterFilename);
            return _universalDocumentRequestCollection.Find(filter).SingleOrDefault();
        }
        public CargowiseUniversalDocumentRequest GetUniversalDocumentRequest(Guid? id)
        {
            var filter = _filterBuilder.Eq(item => item.Id, id);
            return _universalDocumentRequestCollection.Find(filter).SingleOrDefault();
        }
        public CargowiseUniversalDocumentRequest UpdateUniversalDocumentRequest(CargowiseUniversalDocumentRequest nativeStaff)
        {
            var filter = _filterBuilder.Eq(item => item.Id, nativeStaff.Id);
            _universalDocumentRequestCollection.ReplaceOne(filter, nativeStaff);
            return GetUniversalDocumentRequest(nativeStaff.Id);
        }
    }
}
