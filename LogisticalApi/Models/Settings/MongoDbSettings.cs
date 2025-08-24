namespace LogisticalApi.Models.Settings
{
    public class MongoDbSettings
    {
        public string Host { get; set; }
        public string Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool UseSSL { get; set; }
        public string PemFilePath { get; set; }
        public string ConnectionString
        {
            get
            {
                if (Username is null
                    || Password is null
                    || Username == ""
                    || Password == "")
                {
                    return $"mongodb://{Host}:{Port}";
                }
                else
                {
                    if(UseSSL)
                    return $"mongodb://{Username}:{Password}@{Host}:{Port}/?tls=true&readPreference=secondaryPreferred&retryWrites=false";
                    else
                    return $"mongodb://{Username}:{Password}@{Host}:{Port}/?authSource=admin";
                }
            }
        }
    }
}
