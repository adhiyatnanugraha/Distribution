using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbSimpleUniversalDocumentRequestRepository: IMDbSimpleUniversalDocumentRequestRepository
    {
        private const string _collectionName = "UniversalDocument";
        private readonly IMongoCollection<CargowiseSimpleUniversalDocumentRequest> _universalDocumentRequestCollection;
        private readonly FilterDefinitionBuilder<CargowiseSimpleUniversalDocumentRequest> _filterBuilder = Builders<CargowiseSimpleUniversalDocumentRequest>.Filter;
        public MDbSimpleUniversalDocumentRequestRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _universalDocumentRequestCollection = database.GetCollection<CargowiseSimpleUniversalDocumentRequest>(_collectionName);
        }
        public CargowiseSimpleUniversalDocumentRequest CreateUniversalDocumentRequest(CargowiseSimpleUniversalDocumentRequest univ)
        {
            // Set date
            univ.CreatedAt = DateTime.UtcNow;
            univ.UpdatedAt = DateTime.UtcNow;

            _universalDocumentRequestCollection.InsertOne(univ);
            return univ;
        }

        public List<CargowiseSimpleUniversalDocumentRequest> GetUniversalDocumentRequestByJobKey(string jobKey)
        {
            var filter = _filterBuilder.And(
                _filterBuilder.Eq(item => item.JobKey, jobKey)
            );

            return _universalDocumentRequestCollection.Find(filter).ToList();
        }

        public CargowiseSimpleUniversalDocumentRequest GetUniversalDocumentRequestByDocumentName(string jobKey, string fileName)
        {
            var filterFileName = _filterBuilder.Eq(item => item.FileName, fileName);
            var filterJobKey = _filterBuilder.Eq(item => item.JobKey, jobKey);

            var combinedFilter = _filterBuilder.And(filterFileName, filterJobKey);

            return _universalDocumentRequestCollection.Find(combinedFilter).SingleOrDefault();
        }

        public List<string> GetFileNamesFromJobKey(string jobKey)
        {
            var filter = _filterBuilder.Eq(item => item.JobKey, jobKey);

            return _universalDocumentRequestCollection
                .Find(filter)
                .Project(item => item.FileName)
                .ToList();
        }

        public CargowiseSimpleUniversalDocumentRequest DeleteUniversalDocumentRequestByJobKeyAndFileName(string jobKey, string fileName)
        {
            var filterFileName = _filterBuilder.Eq(item => item.FileName, fileName);
            var filterJobKey = _filterBuilder.Eq(item => item.JobKey, jobKey);
            var combinedFilter = _filterBuilder.And(filterFileName, filterJobKey);

            // Remove this data from database as it's already been uploaded
            return _universalDocumentRequestCollection.FindOneAndDelete(combinedFilter);
        }
    }
}
