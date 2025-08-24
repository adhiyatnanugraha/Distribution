using CargowiseLibrary.UniversalTransaction;

namespace LogisticalApi.Models.CargowiseData
{
    public class CargowiseUniversalTransaction
    {
        public Guid Id { get; set; }
        public UniversalTransactionData UniversalTransactionData { get; set; }
        public string DataSourceKey { get; set; }
        public string LedgerType { get; set; }
        public string JobKey { get; set; }
        public string SftpFileName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime DeletedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? DeletedBy { get; set; }
        public bool IsDeleted { get; set; }
    }
}
