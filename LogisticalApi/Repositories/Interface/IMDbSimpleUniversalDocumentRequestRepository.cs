using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public interface IMDbSimpleUniversalDocumentRequestRepository
    {
        public CargowiseSimpleUniversalDocumentRequest CreateUniversalDocumentRequest(CargowiseSimpleUniversalDocumentRequest univ);
        public List<CargowiseSimpleUniversalDocumentRequest> GetUniversalDocumentRequestByJobKey(string jobKey);
        public CargowiseSimpleUniversalDocumentRequest GetUniversalDocumentRequestByDocumentName(string jobKey, string fileName);
        public List<string> GetFileNamesFromJobKey(string jobKey);
        CargowiseSimpleUniversalDocumentRequest DeleteUniversalDocumentRequestByJobKeyAndFileName(string jobKey, string fileName);
    }
}
