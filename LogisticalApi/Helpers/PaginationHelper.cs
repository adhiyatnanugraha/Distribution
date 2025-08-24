using LogisticalApi.Dtos.Pagination;
using LogisticalApi.Services.Interface;

namespace LogisticalApi.Helpers
{
    public static class PaginationHelper
    {
        public static PagedResponseDto<List<T>> CreatePagedReponse<T>(List<Models.LoglinesContainer> data, List<T> pagedData, PaginationFilterDto validFilter, int totalRecords, IUriService uriService, string route, string search, int Index_start, int Index_end)
        {

            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(1);
            var respose = new PagedResponseDto<List<T>>(pagedData);

            var totalPages = ((double)totalRecords / (double)page);
            int roundedTotalPages = Convert.ToInt32(Math.Ceiling(totalPages));
            int totalItems = totalRecords;

            var meta = new MetaResponse(validFilter.PageNumber, roundedTotalPages, validFilter.PageSize,  roundedTotalPages, totalItems, Index_start, Index_end);

            Uri NextPage = null;
            Uri PreviousPage = null;
            Uri FirstPage = null;
            Uri LastPage = null;

            if (string.IsNullOrEmpty(search))
            {
                NextPage =
                    number >= 1 && number < roundedTotalPages
                    ? uriService.GetPageUri(new PaginationFilterDto(number + 1, page), route)
                    : null;

                PreviousPage =
                    number - 1 >= 1 && number <= roundedTotalPages
                    ? uriService.GetPageUri(new PaginationFilterDto(number - 1, page), route)
                    : null;

                FirstPage = uriService.GetPageUri(new PaginationFilterDto(1, page), route);
                LastPage = uriService.GetPageUri(new PaginationFilterDto(roundedTotalPages, page), route);
            }
            else
            {
                NextPage =
                    number >= 1 && number < roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number + 1, page), route, search)
                    : null;

                PreviousPage =
                    number - 1 >= 1 && number <= roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number - 1, page), route, search)
                    : null;

                FirstPage = uriService.GetPageSearchUri(new PaginationFilterDto(1, page), route, search);
                LastPage = uriService.GetPageSearchUri(new PaginationFilterDto(roundedTotalPages, page), route, search);
            }

            var links = new LinksResponse(NextPage, PreviousPage, FirstPage, LastPage);
            respose.Meta = meta;
            respose.Links = links;
            respose.Search = search;
    
            
            return respose;
        }
        public static PagedResponseDto<List<T>> CreatePagedReponse<T>(List<T> pagedData, PaginationFilterDto validFilter, int totalRecords,  IUriService uriService, string route, object search = null, int IndexStart = 1, int IndexEnd = 50)
        {

            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(1);
            var respose = new PagedResponseDto<List<T>>(pagedData);

            var totalPages = ((double)totalRecords / (double)page);
            int roundedTotalPages = Convert.ToInt32(Math.Ceiling(totalPages));
            int totalItems = totalRecords;

            var meta = new MetaResponse(validFilter.PageNumber, roundedTotalPages, validFilter.PageSize, roundedTotalPages, totalItems, IndexStart, IndexEnd);

            Uri NextPage = null;
            Uri PreviousPage = null;
            Uri FirstPage = null;
            Uri LastPage = null;

            if (search == null)
            {
                NextPage =
                    number >= 1 && number < roundedTotalPages
                    ? uriService.GetPageUri(new PaginationFilterDto(number + 1, page), route)
                    : null;

                PreviousPage =
                    number - 1 >= 1 && number <= roundedTotalPages
                    ? uriService.GetPageUri(new PaginationFilterDto(number - 1, page), route)
                    : null;

                FirstPage = uriService.GetPageUri(new PaginationFilterDto(1, page), route);
                LastPage = uriService.GetPageUri(new PaginationFilterDto(roundedTotalPages, page), route);
            }
            else if (search is PaginationFilterShipmentByListDto)
            {
                NextPage =
                    number >= 1 && number < roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number + 1, page), route, (PaginationFilterShipmentByListDto)search)
                    : null;

                PreviousPage =
                    number - 1 >= 1 && number <= roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number - 1, page), route, (PaginationFilterShipmentByListDto)search)
                    : null;

                FirstPage = uriService.GetPageSearchUri(new PaginationFilterDto(1, page), route, (PaginationFilterShipmentByListDto)search);
                LastPage = uriService.GetPageSearchUri(new PaginationFilterDto(roundedTotalPages, page), route, (PaginationFilterShipmentByListDto)search);
            }
            else if (search is PaginationFilterBookingDto)
            {
                NextPage =
                    number >= 1 && number < roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number + 1, page), route, (PaginationFilterBookingDto)search)
                    : null;

                PreviousPage =
                    number - 1 >= 1 && number <= roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number - 1, page), route, (PaginationFilterBookingDto)search)
                    : null;

                FirstPage = uriService.GetPageSearchUri(new PaginationFilterDto(1, page), route, (PaginationFilterBookingDto)search);
                LastPage = uriService.GetPageSearchUri(new PaginationFilterDto(roundedTotalPages, page), route, (PaginationFilterBookingDto)search);
            }

            var links = new LinksResponse(NextPage, PreviousPage, FirstPage, LastPage);
            respose.Meta = meta;
            respose.Links = links;
            return respose;
        }

        public static PagedResponseDto<List<T>> CreatePagedReponse<T>(List<T> pagedData, Object stats, PaginationFilterDto validFilter, int totalRecords, IUriService uriService, string route, object search = null, int IndexStart = 1, int IndexEnd = 50)
        {

            int number = validFilter.PageNumber.GetValueOrDefault(1);
            int page = validFilter.PageSize.GetValueOrDefault(1);
            var respose = new PagedResponseDto<List<T>>(pagedData);
            respose.Additionals = stats;

            var totalPages = ((double)totalRecords / (double)page);
            int roundedTotalPages = Convert.ToInt32(Math.Ceiling(totalPages));
            int totalItems = totalRecords;

            var meta = new MetaResponse(validFilter.PageNumber, roundedTotalPages, validFilter.PageSize, roundedTotalPages, totalItems, IndexStart, IndexEnd);

            Uri NextPage = null;
            Uri PreviousPage = null;
            Uri FirstPage = null;
            Uri LastPage = null;

            if (search == null)
            {
                NextPage =
                    number >= 1 && number < roundedTotalPages
                    ? uriService.GetPageUri(new PaginationFilterDto(number + 1, page), route)
                    : null;

                PreviousPage =
                    number - 1 >= 1 && number <= roundedTotalPages
                    ? uriService.GetPageUri(new PaginationFilterDto(number - 1, page), route)
                    : null;

                FirstPage = uriService.GetPageUri(new PaginationFilterDto(1, page), route);
                LastPage = uriService.GetPageUri(new PaginationFilterDto(roundedTotalPages, page), route);
            }
            else if (search is PaginationFilterShipmentByListDto)
            {
                NextPage =
                    number >= 1 && number < roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number + 1, page), route, (PaginationFilterShipmentByListDto)search)
                    : null;

                PreviousPage =
                    number - 1 >= 1 && number <= roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number - 1, page), route, (PaginationFilterShipmentByListDto)search)
                    : null;

                FirstPage = uriService.GetPageSearchUri(new PaginationFilterDto(1, page), route, (PaginationFilterShipmentByListDto)search);
                LastPage = uriService.GetPageSearchUri(new PaginationFilterDto(roundedTotalPages, page), route, (PaginationFilterShipmentByListDto)search);
            }
            else if (search is PaginationFilterBookingDto)
            {
                NextPage =
                    number >= 1 && number < roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number + 1, page), route, (PaginationFilterBookingDto)search)
                    : null;

                PreviousPage =
                    number - 1 >= 1 && number <= roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number - 1, page), route, (PaginationFilterBookingDto)search)
                    : null;

                FirstPage = uriService.GetPageSearchUri(new PaginationFilterDto(1, page), route, (PaginationFilterBookingDto)search);
                LastPage = uriService.GetPageSearchUri(new PaginationFilterDto(roundedTotalPages, page), route, (PaginationFilterBookingDto)search);
            } else if (search is string)
            {
                respose.Search = (string)search;

                NextPage =
                    number >= 1 && number < roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number + 1, page), route, (string)search)
                    : null;

                PreviousPage =
                    number - 1 >= 1 && number <= roundedTotalPages
                    ? uriService.GetPageSearchUri(new PaginationFilterDto(number - 1, page), route, (string)search)
                    : null;

                FirstPage = uriService.GetPageSearchUri(new PaginationFilterDto(1, page), route, (string)search);
                LastPage = uriService.GetPageSearchUri(new PaginationFilterDto(roundedTotalPages, page), route, (string)search);
            }

            var links = new LinksResponse(NextPage, PreviousPage, FirstPage, LastPage);
            respose.Meta = meta;
            respose.Links = links;
            return respose;
        }
    }
}