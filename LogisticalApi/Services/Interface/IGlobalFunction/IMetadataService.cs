using LogisticalApi.Dtos;
using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Helpers;
using LogisticalApi.Models.LoglinesPreview;

namespace LogisticalApi.Services.Interface.IGlobalFunction
{
    public interface IMetadataService
    {
        IEnumerable<LoglinesCurrency> GetCurrency(string? currency);
        IEnumerable<string> GetCountries(string? country);
        string GetCountryById(string countryId);
        IEnumerable<CargowiseNativeCountrySimplifiedDto> GetCountry(PaginationFilterDto paginationFilterDto);
        IEnumerable<CargowiseNativeStateSimplifiedDto> GetStates(PaginationFilterDto paginationFilterDto);
        IEnumerable<BranchMetadata> GetBranch(string? branch);
        IEnumerable<ContactDto> GetBranchEmailAddress(string? branch);
        object GetPort(string? origin, string? destination);
        object GetPort(string portCode);
        object GetConsigneeConsignor(string? companySearch);
        object GetContainerMode(string? containerSearch, string? transportMode);
        object GetDocumentType(string? type);
        IEnumerable<BranchMetadata> GetBranchOrg(string? branch);

    }
}
