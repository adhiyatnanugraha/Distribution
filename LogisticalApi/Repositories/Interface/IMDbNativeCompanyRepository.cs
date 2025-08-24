using CargowiseLibrary.NativeCompany;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbNativeCompanyRepository
    {
        CargowiseNativeCompany CreateNativeCompany(CargowiseNativeCompany nativeCompany);
        CargowiseNativeCompany UpdateNativeCompany(CargowiseNativeCompany nativeCompany);
        CargowiseNativeCompany CreateOrUpdateNativeCompany(CargowiseNativeCompany nativeCompany);
        List<CargowiseNativeCompany> GetAllNativeCompanies();
        CargowiseNativeCompany GetNativeCompanyByPk(string pk);
        CargowiseNativeCompany GetNativeCompanyByPk(Guid pk);
        CargowiseNativeCompany GetNativeCompanyByCode(string code);
        CargowiseNativeCompany GetNativeCompanyByBranchCode(string branchCode);
        IEnumerable<CargowiseNativeCompany> GetNativeCompanyByBranchCodeOrName(string? keyword);
        IEnumerable<NativeCompanyGlbBranch> GetNativeCompanyGlbBranchesByKeyword(string? keyword);
        CargowiseNativeCompany GetNativeCompanyByOrganizationCode(string organizationCode);
        List<CargowiseNativeCompany> GetNativeCompanyByFilter(PaginationFilterDto paginationFilterDto);
        long GetNativeCompanyByFilterCount(PaginationFilterDto paginationFilterDto);
    }
}
