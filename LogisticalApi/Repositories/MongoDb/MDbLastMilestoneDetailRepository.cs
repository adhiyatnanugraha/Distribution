using LogisticalApi.Models.Settings;
using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbLastMilestoneDetailRepository : IMDbLastMilestoneDetailRepository
    {
        private const string _collectionName = "LastMilestoneDetails";
        private readonly IMongoCollection<LastMilestonesDetail> _lastMilestoneDetail;
        private readonly FilterDefinitionBuilder<LastMilestonesDetail> _filterBuilder = Builders<LastMilestonesDetail>.Filter;
        public MDbLastMilestoneDetailRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            _lastMilestoneDetail = database.GetCollection<LastMilestonesDetail>(_collectionName);
        }

        public IEnumerable<LastMilestonesDetail> GetMilestoneByShipmentId(string ShipmentNo)
        {
            var filterShipmentNo = _filterBuilder.Eq(item => item.ShipmentNo, ShipmentNo);
            return _lastMilestoneDetail.Find(filterShipmentNo).ToList();

        }

        public IEnumerable<LastMilestonesDetail> CreateMilestoneDetail(LastMilestonesDetail lastMilestoneDetails)
        {
            _lastMilestoneDetail.InsertOne(lastMilestoneDetails);
            return this.GetMilestoneByShipmentId(lastMilestoneDetails.ShipmentNo);
        }
        public LastMilestonesDetail CreateAndUpdateMilestoneDetailOnDB(LastMilestonesDetail lastMilestoneDetails)
        {
            var filterJobNo = _filterBuilder.Eq(num => num.ShipmentNo, lastMilestoneDetails.ShipmentNo);
            var filtered = _lastMilestoneDetail.Find(filterJobNo);
            if (filtered != null)
            {
                _lastMilestoneDetail.DeleteMany(filterJobNo);
                _lastMilestoneDetail.InsertOne(lastMilestoneDetails);
                return filtered.FirstOrDefault();
            }
            else
            {
                _lastMilestoneDetail.InsertOne(lastMilestoneDetails);
                return filtered.FirstOrDefault();
            }

        }
    }
}
