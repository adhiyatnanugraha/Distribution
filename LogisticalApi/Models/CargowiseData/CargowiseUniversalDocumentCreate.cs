using System.ComponentModel.DataAnnotations;
using CargowiseLibrary.UniversalEvent;

namespace LogisticalApi.Models.CargowiseData
{
    public class CargowiseUniversalDocumentCreate
    {
        public string JobKey { get; set; }
        public CargowiseJobType JobType { get; set; }
        public string DocumentTypeCode { get; set; }
        public IFormFile File { get; set; }
    }
}
