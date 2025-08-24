using CargowiseLibrary.UniversalDocumentRequest;
using CargowiseLibrary.UniversalResponse;
using LogisticalApi.Models.CargowiseData;
using Microsoft.AspNetCore.Mvc;

namespace LogisticalApi.Services.Interface.IUniversal
{
    public interface IUniversalDocumentRequestService
    {
        CargowiseUniversalDocumentRequest CreateUniversalDocument(CargowiseUniversalDocumentRequest newCargowiseUniversalDocument);
        CargowiseUniversalDocumentRequest GetUniversalDocumentByCustomDeclarationKeyAndFileName(string customDeclarationKey, string fileName);
        UniversalResponseData GetUniversalDocumentFromCargowise(DataTarget dataTarget);
        CargowiseUniversalDocumentRequest UpdateUniversalDocument(CargowiseUniversalDocumentRequest cargowiseUniversalDocument);
        CargowiseSimpleUniversalDocumentRequest UploadUniversalDocumentToDatabase(CargowiseUniversalDocumentCreate doc);
        CargowiseSimpleUniversalDocumentRequest UploadUniversalDocumentToWiseCloudAndDatabase(CargowiseUniversalDocumentCreate doc);
        List<CargowiseSimpleUniversalDocumentRequest> GetUniversalDocumentRequestByJobKey(string jobKey);
        FileContentResult GetUniversalDocumentRequestByDocumentName(string jobKey, string fileName);
        List<CargowiseSimpleUniversalDocumentRequest> MoveEDocsToCargowise(string oldJobKey, string newJobKey);
    }
}
