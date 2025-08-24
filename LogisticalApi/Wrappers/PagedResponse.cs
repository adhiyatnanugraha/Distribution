using LogisticalApi.Dtos.Pagination;

namespace LogisticalApi.Wrappers
{
    public class PagedResponse<T> : Response<T>
    {
        public MetaResponse Meta { get; set; }
        public LinksResponse Links { get; set; }
        public string Search { get; set; }


        public PagedResponse(T data)
        {
            this.Data = data;
            this.Message = null;
            this.IsSuccess = true;
        }
    }
}
