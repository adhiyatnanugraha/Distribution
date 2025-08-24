using LogisticalApi.Models;
namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbFileUploadRepository
    {
        EDocumentation GetEDocumentation(string id);
        EDocumentation GetEDocumentationByFileName(string fileName);
        EDocumentation GetAllEDocsInfo();
        IEnumerable<EDocumentation> GetEDocForShipment(string shipmentNo);
        EDocumentation SaveFileInfoToDb(EDocumentation edocumentation);
        bool DeleteEDocumentation(string id);
    }
}
