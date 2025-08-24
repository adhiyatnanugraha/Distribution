namespace LogisticalApi.Models
{
    public class MinioSettings
    {
        public string EndPoint { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string Bucket { get; set; }
        public string Region { get; set; }
    }
}
