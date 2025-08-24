using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbUniversalDocumentRequestRepository
    {
        public CargowiseUniversalDocumentRequest CreateUniversalDocumentRequest(CargowiseUniversalDocumentRequest univ);
        public CargowiseUniversalDocumentRequest GetUniversalDocumentRequestByCustomDeclarationKeyAndFileName(string key, string fileName);
        public CargowiseUniversalDocumentRequest UpdateUniversalDocumentRequest(CargowiseUniversalDocumentRequest nativeStaff);
    }
}
