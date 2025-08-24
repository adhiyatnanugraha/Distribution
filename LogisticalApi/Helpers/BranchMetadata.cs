namespace LogisticalApi.Helpers
{
    public class BranchMetadata
    {
        public string Id { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string OrganizationCode { get; set; }
        public string Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostCode { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
        public string? CompanyName { get; set; }
    }
}
