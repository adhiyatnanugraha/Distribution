namespace LogisticalApi.Models
{
    public class Role
    {
        public RoleType RoleType { get; set; }
        public string Department { get; set; } = string.Empty;
        public string RoleDescription { get; set; } = string.Empty;
        public DateTime UpdateAt { get; set; } = DateTime.Now;
        

    }

    public class UserRights
    {
        public Role Role { get; set; }
        public List<Branches> Branches { get; set; }

    }

    public class  Branches
    {
        public string Code { get; set; }
        public List<ModuleAccess>? ModuleAccessList { get; set; }
    }
    public class DefaultBranch
    {
        public string Name { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class SalesPerson
    {   
        public Branchs Branchs { get; set; } = new Branchs();
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }   

    public class Branchs
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
    public enum RoleType
    {
        Admin,
        Management,
        Regular 
    }

}
