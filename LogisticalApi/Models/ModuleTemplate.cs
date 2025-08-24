namespace LogisticalApi.Models
{
    public class ModuleTemplates
    {
        public Guid Id { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public bool Visibility { get; set; }
        public List<Portal> PortalAccess { get; set; }
    }

    public enum Portal
    {
        customer,
        vendor,
        crm,
        controltower,
        supportingmodule,
        agent
    }
}
