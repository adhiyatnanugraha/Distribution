using LogisticalApi.Models;

namespace LogisticalApi.Services.Interface
{
    public interface IMinioService
    {
        public Task UploadFileAsync(string objectName, Stream stream, string fileType, string? shipmentNo, string? documentType);
        public Task<Stream> DownloadFileAsync(string objectName, string? shipmentNo);
        EDocumentation GetEDocumentation(string id);
        EDocumentation GetEDocumentationByFileName(string fileName);
        EDocumentation GetAllEDocsInfo();
        public Task DeleteFileAsync(string id, string objectName, string? shipmentNo);

    }
}
