using LogisticalApi.Models;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbBookingFormOptionsRepository : IMDbBookingFormOptionsRepository
    {
        private const string collectionName = "BookingFormOptions";

        private readonly IMongoCollection<BookingFormOptions> _bookingFormOptions;

        public MDbBookingFormOptionsRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _bookingFormOptions = database.GetCollection<BookingFormOptions>(collectionName);
        }

        public IEnumerable<BookingFormOptions> GetBookingFormOptions()
        {
            var result = _bookingFormOptions.Find(new BsonDocument()).ToList();
            return result;
        }
    }
}
