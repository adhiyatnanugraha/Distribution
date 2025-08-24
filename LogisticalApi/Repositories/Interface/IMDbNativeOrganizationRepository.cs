using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;

namespace LogisticalApi.Repositories.Interface
{
    public interface IMDbNativeOrganizationRepository
    {
        CargowiseNativeOrganization CreateOrUpdateNativeOrganization(CargowiseNativeOrganization nativeOrganization);
        CargowiseNativeOrganization CreateNativeOrganization(CargowiseNativeOrganization nativeOrganization);
        CargowiseNativeOrganization GetNativeOrganization(string pk);
        CargowiseNativeOrganization GetNativeOrganizationByName(string name);
        CargowiseNativeOrganization GetNativeOrganizationByOrgCode(string orgCode);
        IEnumerable<CargowiseNativeOrganization> GetNativeOrganizations();
        IEnumerable<CargowiseNativeOrganization> GetNativeOrganizationsSearch(string search);
        IEnumerable<CargowiseNativeOrganization> GetOrganizationsWithMainOfficeAddress(string code);
        IEnumerable<CargowiseNativeOrganization> GetNativeOrganizationsMetaData(string company);

        IEnumerable<CargowiseNativeOrganization> GetNativeOrganizationsSearch(PaginationFilterDto paginationFilterDto, string? addressType = "");
        long GetNativeOrganizationsSearchCount(PaginationFilterDto paginationFilterDto, string? addressType = "");
    }
}
