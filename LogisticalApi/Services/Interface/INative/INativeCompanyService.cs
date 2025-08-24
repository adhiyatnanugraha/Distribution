using CargowiseLibrary.NativeCompany;
using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Models;
using LogisticalApi.Models.CargowiseData;
using System.Collections.Generic;

namespace LogisticalApi.Services.Interface.INative
{
    public interface INativeCompanyService
    {
        List<CargowiseNativeCompanyDto> GenerateCompanyData(Stream stream);
        CargowiseNativeCompanyDto GetNativeCompanyByCode(string code);
        CargowiseNativeCompanyDto GetNativeCompanyByBranchCode(string branchCode);
        List<CargowiseNativeCompanySimplifiedDto> GetSimplifiedNativeCompanyByFilter(PaginationFilterDto filter);
        long GetSimplifiedNativeCompanyByFilterCount(PaginationFilterDto filter);
        object GetCompanyXMLData();
    }
}
