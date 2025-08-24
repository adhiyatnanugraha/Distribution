using LogisticalApi.Models.Settings;
using LogisticalApi.Models.ShipmentDetails;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbProductLinesRepository : IMDbProductLinesRepository
    {
        private const string collectionName = "ProductLines";
        private readonly IMongoCollection<GoodsPackDetail> productLines;
        private readonly FilterDefinitionBuilder<GoodsPackDetail> filterBuilder = Builders<GoodsPackDetail>.Filter;
        public MDbProductLinesRepository(IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            productLines = database.GetCollection<GoodsPackDetail>(collectionName);
        }

        public IEnumerable<GoodsPackDetail> GetProductLinesByShipmentId(string ShipmentNo)
        {
            var filterShipmentNo = filterBuilder.Eq(item => item.ShipmentNo, ShipmentNo);
            return productLines.Find(filterShipmentNo).ToList();
        }

        public IEnumerable<GoodsPackDetail> CreateProductLines(GoodsPackDetail productLine)
        {
            productLines.InsertOne(productLine);
            return this.GetProductLinesByShipmentId(productLine.ShipmentNo);
        }
        public GoodsPackDetail CreateAndUpdateProductLinesOnDB(GoodsPackDetail productLine)
        {
            var filterJobNo = filterBuilder.Eq(num => num.ShipmentNo, productLine.ShipmentNo);
            var filtered = productLines.Find(filterJobNo);

            if (filtered != null)
            {
                productLines.DeleteMany(filterJobNo);
                productLines.InsertOne(productLine);
                return filtered.SingleOrDefault();
            }
            else
            {
                productLines.InsertOne(productLine);
                return filtered.SingleOrDefault();

            }

        }
    }
}
