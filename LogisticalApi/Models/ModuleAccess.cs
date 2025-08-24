namespace LogisticalApi.Models
{
    public class ModuleAccess
    {
        public Guid ModuleTemplateId { get; set; }
        public string? ModuleTemplateName { get; set; } = string.Empty;
        public Access Access { get; set; }
    }

    public class Access
    {
        public bool ReadandWrite { get; set; }
    }

}
