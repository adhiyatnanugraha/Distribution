using DocumentFormat.OpenXml.Wordprocessing;

namespace LogisticalApi.Dtos.Pagination
{
    public class PaginationFilterDto
    {
        //public int? PageNumber { get; set; }
        //public int? PageSize { get; set; }
        private int? _pageNumber;
        private int? _pageSize;
        public int? PageNumber
        {
            get => _pageNumber ?? 1;
            set => _pageNumber = (value < 1) ? 1 : value;
        }

        public int? PageSize
        {
            get => _pageSize ?? 50;
            set => _pageSize = (value > 50 || value < 1) ? 50 : value;
        }
        public string? Search { get; set; }
        public string? Status { get; set; }
        public PaginationFilterDto()
        {
            PageNumber = 1;
            PageSize = 50;
        }
        public PaginationFilterDto(int? pageNumber, int? pageSize)
        {
            PageNumber = pageNumber < 1 ? 1 : pageNumber;
            PageSize = pageSize > 50 ? 50 : pageSize;
        }
    }
}