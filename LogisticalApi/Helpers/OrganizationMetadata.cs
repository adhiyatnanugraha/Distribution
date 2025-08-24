using CargowiseLibrary.NativeOrganization;

namespace LogisticalApi.Helpers
{
    public class OrganizationMetadata
    {
        public string Id { get; set; }
        public string Company { get; set; }
        public string Address1 { get; set; }
        public string? Address2 { get; set; }
        public string AddressType { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostCode { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
        public string? EoriNumber { get; set; }
        public UNLOCO? Unloco { get; set; }
    }
}
