using LogisticalApi.Dtos.Pagination;

namespace LogisticalApi.Services.Interface
{
    public interface IUriService
    {
        Uri GetPageUri(PaginationFilterDto filter, string route);
        Uri GetPageSearchUri(PaginationFilterDto filter, string route, string search);
        Uri GetPageSearchUri(PaginationFilterDto filter, string route, object search);
    }
}
