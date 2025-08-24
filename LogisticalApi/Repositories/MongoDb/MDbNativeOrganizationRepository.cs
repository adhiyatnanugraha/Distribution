using CargowiseLibrary.NativeCompany;
using CargowiseLibrary.NativeOrganization;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbNativeOrganizationRepository : IMDbNativeOrganizationRepository
    {
        private const string collectionName = "NativeOrganizations";

        private readonly IMongoCollection<CargowiseNativeOrganization> cargowiseNativeOrganizationCollection;
        private readonly FilterDefinitionBuilder<CargowiseNativeOrganization> filterBuilder = Builders<CargowiseNativeOrganization>.Filter;

        public MDbNativeOrganizationRepository(
            IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            cargowiseNativeOrganizationCollection = database.GetCollection<CargowiseNativeOrganization>(collectionName);
        }

        public CargowiseNativeOrganization CreateNativeOrganization(CargowiseNativeOrganization nativeOrganization)
        {
            cargowiseNativeOrganizationCollection.InsertOne(nativeOrganization);
            return GetNativeOrganization(nativeOrganization.NativeOrganizationData.PK);
        }

        public CargowiseNativeOrganization CreateOrUpdateNativeOrganization(CargowiseNativeOrganization nativeOrganization)
        {
            if (nativeOrganization?.NativeOrganizationData == null)
                throw new ArgumentNullException(nameof(nativeOrganization), "Native organization data cannot be null");

            var filter = Builders<CargowiseNativeOrganization>.Filter.Eq(
                item => item.NativeOrganizationData.PK,
                nativeOrganization.NativeOrganizationData.PK
            );

            var existingData = cargowiseNativeOrganizationCollection.Find(filter).FirstOrDefault();

            if (existingData == null)
            {
                cargowiseNativeOrganizationCollection.InsertOne(nativeOrganization);
                return nativeOrganization;
            }
            else
            {
                var update = Builders<CargowiseNativeOrganization>.Update
                    .Set(item => item.NativeOrganizationData, nativeOrganization.NativeOrganizationData)
                    .Set(item => item.UpdatedAt, DateTime.Now);

                var result = cargowiseNativeOrganizationCollection.UpdateOne(filter, update);

                return nativeOrganization;
            }
        }


        public CargowiseNativeOrganization GetNativeOrganization(string pk)
        {
            var filter = filterBuilder.Eq(item => item.NativeOrganizationData.PK, pk);
            return cargowiseNativeOrganizationCollection.Find(filter).SingleOrDefault();
        }

        public IEnumerable<CargowiseNativeOrganization> GetOrganizationsWithMainOfficeAddress(string code)
        {
            var filter = filterBuilder.And(
                filterBuilder.Eq(x => x.NativeOrganizationData.Code, code),
                filterBuilder.ElemMatch(
                    x => x.NativeOrganizationData.OrgAddressCollection,
                    addressCollection => addressCollection.OrgAddressCapabilityCollection.Any(
                        capability => capability.AddressType == "OFC" && capability.IsMainAddress == true
                    )
                )
            );

            return cargowiseNativeOrganizationCollection.Find(filter).ToList();
        }

        public CargowiseNativeOrganization GetNativeOrganizationByName(string name)
        {
            var filter = filterBuilder.Eq(item => item.NativeOrganizationData.FullName, name);
            return cargowiseNativeOrganizationCollection.Find(filter).SingleOrDefault();
        }
        public CargowiseNativeOrganization GetNativeOrganizationByOrgCode(string orgCode)
        {
            var filter = filterBuilder.Eq(item => item.NativeOrganizationData.Code, orgCode);
            return cargowiseNativeOrganizationCollection.Find(filter).SingleOrDefault();
        }
        public IEnumerable<CargowiseNativeOrganization> GetNativeOrganizations()
        {
            return cargowiseNativeOrganizationCollection.Find(new BsonDocument()).ToList();
        }
        public IEnumerable<CargowiseNativeOrganization> GetNativeOrganizationsMetaData(string companyName)
        {
            var consigneeFilter = filterBuilder.Where(o => o.NativeOrganizationData.IsConsignee == true);
            var consignorFilter = filterBuilder.Where(o => o.NativeOrganizationData.IsConsignor == true);

            if (!string.IsNullOrEmpty(companyName))
            {
                var nameFilter = filterBuilder.Where(o => o.NativeOrganizationData.FullName.ToLower().Contains(companyName.ToLower()));
                consigneeFilter &= nameFilter;
                consignorFilter &= nameFilter;
            }

            var consignees = cargowiseNativeOrganizationCollection.Find(consigneeFilter).Limit(5).ToList();
            var consignors = cargowiseNativeOrganizationCollection.Find(consignorFilter).Limit(5).ToList();

            return consignees.Concat(consignors);
        }


        public IEnumerable<CargowiseNativeOrganization> GetNativeOrganizationsSearch(string search)
        {

            var filter = filterBuilder.Empty;

            if (search == null)
            {
                return cargowiseNativeOrganizationCollection.Find(new BsonDocument()).ToList();
            }

            // * SEARCH ANY COLUMN IN TABLE
            filter = filterBuilder.Or(
                filterBuilder.Regex(item => item.NativeOrganizationData.Code, new BsonRegularExpression(search, "i")),
                filterBuilder.Regex(item => item.NativeOrganizationData.FullName, new BsonRegularExpression(search, "i"))
            );

            return cargowiseNativeOrganizationCollection.Find(filter).Limit(10).ToList();

        }

        public IEnumerable<CargowiseNativeOrganization> GetNativeOrganizationsSearch(PaginationFilterDto paginationFilterDto, string? addressType = "")
        {
            var search = (paginationFilterDto.Search ?? string.Empty).ToLower();
            var filter = filterBuilder.Where(organization => organization.NativeOrganizationData.IsActive);

            if (!string.IsNullOrEmpty(search))
            {
                filter = Builders<CargowiseNativeOrganization>.Filter.Or(
                    Builders<CargowiseNativeOrganization>.Filter.Regex(organization => organization.NativeOrganizationData.Code, new BsonRegularExpression(search, "i")),
                    Builders<CargowiseNativeOrganization>.Filter.Regex(organization => organization.NativeOrganizationData.FullName, new BsonRegularExpression(search, "i"))
                );
            }

            if (!String.IsNullOrEmpty(addressType))
            {
                switch (addressType.ToLower())
                {
                    case "consignee":
                        var consigneeFilter = Builders<CargowiseNativeOrganization>.Filter.Where(
                            organization => organization.NativeOrganizationData.IsConsignee);
                        filter = Builders<CargowiseNativeOrganization>.Filter.And(filter, consigneeFilter);
                        break;

                    case "consignor":
                        var consignorFilter = Builders<CargowiseNativeOrganization>.Filter.Where(
                            organization => organization.NativeOrganizationData.IsConsignor);
                        filter = Builders<CargowiseNativeOrganization>.Filter.And(filter, consignorFilter);
                        break;
                    case "forwarder":
                        var forwarderFilter = Builders<CargowiseNativeOrganization>.Filter.Where(
                            organization => organization.NativeOrganizationData.IsForwarder);
                        filter = Builders<CargowiseNativeOrganization>.Filter.And(filter, forwarderFilter);
                        break;

                    default:
                        // You may want to ignore or apply a default filter
                        break;
                }
            }

            return cargowiseNativeOrganizationCollection
                .Find(filter)
                .Skip((paginationFilterDto.PageNumber - 1) * paginationFilterDto.PageSize)
                .Limit(paginationFilterDto.PageSize)
                .ToList();
        }

        public long GetNativeOrganizationsSearchCount(PaginationFilterDto paginationFilterDto, string? addressType = "")
        {
            var search = (paginationFilterDto.Search ?? string.Empty).ToLower();
            var filter = filterBuilder.Where(organization => organization.NativeOrganizationData.IsActive);

            if (!string.IsNullOrEmpty(search))
            {
                filter = Builders<CargowiseNativeOrganization>.Filter.Or(
                    Builders<CargowiseNativeOrganization>.Filter.Regex(organization => organization.NativeOrganizationData.Code, new BsonRegularExpression(search, "i")),
                    Builders<CargowiseNativeOrganization>.Filter.Regex(organization => organization.NativeOrganizationData.FullName, new BsonRegularExpression(search, "i"))
                );
            }

            if (!String.IsNullOrEmpty(addressType))
            {
                switch (addressType.ToLower())
                {
                    case "consignee":
                        var consigneeFilter = Builders<CargowiseNativeOrganization>.Filter.Where(
                            organization => organization.NativeOrganizationData.IsConsignee);
                        filter = Builders<CargowiseNativeOrganization>.Filter.And(filter, consigneeFilter);
                        break;

                    case "consignor":
                        var consignorFilter = Builders<CargowiseNativeOrganization>.Filter.Where(
                            organization => organization.NativeOrganizationData.IsConsignor);
                        filter = Builders<CargowiseNativeOrganization>.Filter.And(filter, consignorFilter);
                        break;

                    default:
                        // You may want to ignore or apply a default filter
                        break;
                }
            }

            return cargowiseNativeOrganizationCollection.CountDocuments(filter);
        }
    }
}
