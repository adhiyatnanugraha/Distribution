using CargowiseLibrary.NativeOrganization;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;

namespace LogisticalApi.Services.Interface.INative
{
    public interface INativeOrganizationService
    {
        CargowiseNativeOrganization CreateOrUpdateNativeOrganization(CargowiseNativeOrganization cargowiseNativeOrganizatio);
        object GetOrganizationXMLData();
        CargowiseNativeOrganization GenerateOrganizationData(Stream stream);
        OrganizationData GetNativeOrganizationByCode(string code);
        IEnumerable<CargowiseNativeOrganization> GetNativeOrganizations();
        IEnumerable<CargowiseNativeOrganization> GetNativeOrganizationsSearch(string search);
        IEnumerable<CargowiseNativeOrganizationSimplifiedDto> GetNativeOrganizationsSearch(PaginationFilterDto paginationFilterDto, string? addressType = "");
        long GetNativeOrganizationsSearchCount(PaginationFilterDto paginationFilterDto, string? addressType = "");
    }
}
