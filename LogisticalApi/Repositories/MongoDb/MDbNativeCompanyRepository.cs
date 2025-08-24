using LogisticalApi.Models.Settings;
using LogisticalApi.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using LogisticalApi.Models.CargowiseData;
using CargowiseLibrary.NativeCompany;
using LogisticalApi.Dtos.Pagination;
using DocumentFormat.OpenXml.Wordprocessing;

namespace LogisticalApi.Repositories.MongoDb
{
    public class MDbNativeCompanyRepository : IMDbNativeCompanyRepository
    {
        private const string collectionName = "NativeCompanies";

        private readonly IMongoCollection<CargowiseNativeCompany> cargowiseNativeCompanyCollection;
        private readonly FilterDefinitionBuilder<CargowiseNativeCompany> filterBuilder = Builders<CargowiseNativeCompany>.Filter;

        public MDbNativeCompanyRepository(
            IMongoClient mongoClient, IOptions<AppSettings> appSettings)
        {
            IMongoDatabase database = mongoClient.GetDatabase(appSettings.Value.DbName);
            cargowiseNativeCompanyCollection = database.GetCollection<CargowiseNativeCompany>(collectionName);
        }

        public CargowiseNativeCompany CreateNativeCompany(CargowiseNativeCompany nativeCompany)
        {
            if (nativeCompany == null)
                throw new ArgumentNullException(nameof(nativeCompany));

            // Set datetime
            nativeCompany.CreatedAt = DateTime.Now;
            nativeCompany.UpdatedAt = DateTime.Now;

            cargowiseNativeCompanyCollection.InsertOne(nativeCompany);
            return nativeCompany;
        }

        public CargowiseNativeCompany UpdateNativeCompany(CargowiseNativeCompany nativeCompany)
        {
            if (nativeCompany == null)
                throw new ArgumentNullException(nameof(nativeCompany));

            var filter = Builders<CargowiseNativeCompany>.Filter.Eq(item => item.Id, nativeCompany.Id);
            var update = Builders<CargowiseNativeCompany>.Update
                .Set(item => item.NativeCompanyData, nativeCompany.NativeCompanyData)
                .Set(item => item.UpdatedAt, DateTime.Now);

            var result = cargowiseNativeCompanyCollection.UpdateOne(filter, update);

            if (result.MatchedCount == 0)
                throw new InvalidOperationException("Update failed. No matching document found.");

            // Optionally fetch updated document if you need it
            return nativeCompany; // or return cargowiseNativeCompanyCollection.Find(filter).FirstOrDefault();
        }

        public CargowiseNativeCompany CreateOrUpdateNativeCompany(CargowiseNativeCompany nativeCompany)
        {
            if (nativeCompany?.NativeCompanyData == null)
                throw new ArgumentNullException(nameof(nativeCompany), "Native company data cannot be null");

            var id = new Guid(nativeCompany.NativeCompanyData.PK);
            var filter = Builders<CargowiseNativeCompany>.Filter.Eq(x => x.Id, id);

            var existingData = cargowiseNativeCompanyCollection.Find(filter).FirstOrDefault();

            if (existingData == null)
            {
                return CreateNativeCompany(nativeCompany);
            }
            else
            {
                return UpdateNativeCompany(nativeCompany);
            }
        }


        #region Get Native Company
        public List<CargowiseNativeCompany> GetAllNativeCompanies()
        {
            return cargowiseNativeCompanyCollection.Find(_ => true).ToList();
        }

        public CargowiseNativeCompany GetNativeCompanyByPk(string pk)
        {
            return GetNativeCompanyByPk(new Guid(pk));
        }
        public CargowiseNativeCompany GetNativeCompanyByPk(Guid pk)
        {
            var filter = filterBuilder.Eq(company => company.Id, pk);
            return cargowiseNativeCompanyCollection.Find(filter).SingleOrDefault();
        }
        public CargowiseNativeCompany GetNativeCompanyByCode(string code)
        {
            var filter = filterBuilder.Eq(company => company.NativeCompanyData.Code, code);
            return cargowiseNativeCompanyCollection.Find(filter).SingleOrDefault();
        }
        public List<CargowiseNativeCompany> GetNativeCompanyByFilter(PaginationFilterDto paginationFilterDto)
        {
            var searchKeyword = (paginationFilterDto.Search ?? String.Empty).ToLower();
            // var filter = filterBuilder.Where(company => company.NativeCompanyData.IsActive);
            var filter = filterBuilder.Eq(company => company.NativeCompanyData.IsActive, true);

            if (!String.IsNullOrEmpty(searchKeyword))
            {
                filter = filterBuilder.Or(
                   filterBuilder.Where(company => company.NativeCompanyData.Code.ToLower().Contains(searchKeyword)),
                   filterBuilder.Where(company => company.NativeCompanyData.Name.ToLower().Contains(searchKeyword))
                );
            }

            return cargowiseNativeCompanyCollection
                .Find(filter)
                .Skip((paginationFilterDto.PageNumber - 1) * paginationFilterDto.PageSize)
                .Limit(paginationFilterDto.PageSize)
                .ToList();
        }
        public long GetNativeCompanyByFilterCount(PaginationFilterDto paginationFilterDto)
        {
            var searchKeyword = (paginationFilterDto.Search ?? string.Empty).ToLower();
            var filter = Builders<CargowiseNativeCompany>.Filter.Empty;

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                filter = Builders<CargowiseNativeCompany>.Filter.Or(
                    Builders<CargowiseNativeCompany>.Filter.Where(company => company.NativeCompanyData.Code.ToLower().Contains(searchKeyword)),
                    Builders<CargowiseNativeCompany>.Filter.Where(company => company.NativeCompanyData.Name.ToLower().Contains(searchKeyword))
                );
            }

            return cargowiseNativeCompanyCollection.CountDocuments(filter);
        }

        public CargowiseNativeCompany GetNativeCompanyByBranchCode(string branchCode)
        {
            var filter = filterBuilder.ElemMatch(
                company => company.NativeCompanyData.GlbBranchCollection,
                branch => branch.Code == branchCode
            );

            return cargowiseNativeCompanyCollection.Find(filter).SingleOrDefault();
        }

        public IEnumerable<CargowiseNativeCompany> GetNativeCompanyByBranchCodeOrName(string? keyword)
        {
            keyword = keyword?.ToLower();

            var filter = filterBuilder.ElemMatch(
                company => company.NativeCompanyData.GlbBranchCollection,
                branch => branch.Code.ToLower().Contains(keyword ?? "") ||
                            branch.BranchName.ToLower().Contains(keyword ?? "")
            );

            return cargowiseNativeCompanyCollection.Find(filter).ToList();
        }

        public IEnumerable<NativeCompanyGlbBranch> GetNativeCompanyGlbBranchesByKeyword(string? keyword)
        {
            keyword = keyword?.ToLower();

            string[] excludeBranchCodes = { "HKC", "FAE" };

            var filter = filterBuilder.And(
                filterBuilder.Eq(company => company.NativeCompanyData.IsActive, true),

                filterBuilder.ElemMatch(
                    company => company.NativeCompanyData.GlbBranchCollection,
                    branch =>
                        (branch.Code.ToLower().Contains(keyword ?? "") ||
                         branch.BranchName.ToLower().Contains(keyword ?? ""))
                        && !excludeBranchCodes.Contains(branch.Code)
                        && branch.IsActive == true
                )
            );

            var cargowiseNativeCompanies = cargowiseNativeCompanyCollection.Find(filter).ToList();

            foreach (var company in cargowiseNativeCompanies)
            {
                foreach (var branch in company.NativeCompanyData.GlbBranchCollection
                    .Where(branch =>
                        (branch.Code.ToLower().Contains(keyword ?? "") ||
                         branch.BranchName.ToLower().Contains(keyword ?? ""))
                        && !excludeBranchCodes.Contains(branch.Code)
                        && branch.IsActive == true))
                {
                    yield return branch;
                }
            }

        }

        public CargowiseNativeCompany GetNativeCompanyByOrganizationCode(string organizationCode)
        {
            var filter = filterBuilder.ElemMatch(
                company => company.NativeCompanyData.GlbBranchCollection,
                branch => branch.OrgProxy.Code == organizationCode
            );

            return cargowiseNativeCompanyCollection.Find(filter).SingleOrDefault();
        }
        #endregion
    }
}
