namespace LogisticalApi.Models
{
    public class UserAccessManagement
    {
        public string RoleType { get; set; }
        public string RoleDescription { get; set; }
        public AccessUser Access { get; set; }
    }
    public class AccessUser
    {
        public bool Create { get; set; }
        public bool Update { get; set; } 
        public bool Delete { get; set; }
    }
}
