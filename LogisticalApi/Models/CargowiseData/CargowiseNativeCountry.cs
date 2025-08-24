using CargowiseLibrary.NativeCountry;

namespace LogisticalApi.Models.CargowiseData
{
    public class CargowiseNativeCountry
    {
        public Guid Id { get; set; }
        public NativeCountry NativeCountryData { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime DeletedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string DeletedBy { get; set; }
        public bool IsDeleted { get; set; }
        public IList<CargowiseNativeCountryState> CargowiseNativeCountryState { get; }
    }

    public class CargowiseNativeCountryState
    {
        public Guid Id { get; set; }
        public NativeCountryRefCountryStates NativeCountryRefCountryStatesData { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime DeletedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string DeletedBy { get; set; }
        public bool IsDeleted { get; set; }
        public Guid CargowiseNativeCountryId { get; set; }
    }
}
