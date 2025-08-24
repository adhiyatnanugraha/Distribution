using CargowiseLibrary.UniversalResponse;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Services.Interface
{
    public interface IDocumentService
    {
        public string UploadFileToAws(string key, string filename, Stream fileData);
        public UniversalResponseData UploadFileToWiseCloud(CargowiseUniversalDocumentRequest file, string key);
    }
}
