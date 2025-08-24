using System.ComponentModel.DataAnnotations;

namespace LogisticalApi.Models.Staff
{
    public class CurrentStaff
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Role { get; set; }
        public string OrgCode { get; set; }
        public string CompanyCode { get; set; }
    }
}
