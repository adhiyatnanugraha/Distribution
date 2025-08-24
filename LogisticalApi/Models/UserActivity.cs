namespace LogisticalApi.Models
{
    public class UserActivity
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string FullName { get; set; }
        public DateTime Time { get; set; }
        public string Module { get; set; }
        public string Action { get; set; }
        public string Description { get; set; }
    }
}
