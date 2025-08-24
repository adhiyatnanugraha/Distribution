using System;
using System.Collections.Generic;

namespace LogisticalApi.Dtos.Pagination
{ 
    public class PagedResponseDto<T> : Response<T>
    {
        public MetaResponse Meta { get; set; }
        public LinksResponse Links { get; set; }
        public string? Search { get; set; }


        public PagedResponseDto(T data)
        {
            this.Data = data;
            this.Message = null;
            this.IsSuccess = true;
        }
    }

    public class Response<T>
    {
        public Response()
        {
        }
        public Response(T data)
        {
            IsSuccess = true;
            Message = string.Empty;
            Data = data;
        }
        public T Data { get; set; }
        public Object Additionals { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

    }
    public class MetaResponse
    {
        public int? Index_start { get; init; }
        public int? Index_end { get; init; }
        public int? Current_page { get; init; }
        public int? Last_page { get; init; }
        public int? Per_page { get; init; }
        public int? Total_page { get; init; }
        public int? Total_Items { get; init; }

        public MetaResponse(int? Current_page, int? Last_page, int? Per_page, int? Total_page, int? Total_items, int? Index_start, int? Index_end)
        {
            this.Current_page = Current_page;
            this.Last_page = Last_page;
            this.Per_page = Per_page;
            this.Total_page = Total_page;
            this.Total_Items = Total_items;
            this.Index_start = Index_start;
            this.Index_end = Index_end;
        }

    }
    public class LinksResponse
    {
        public Uri Next_page { get; init; }
        public Uri Previous_page { get; init; }
        public Uri First_page { get; init; }
        public Uri Last_page { get; init; }

        public LinksResponse(Uri Next_page, Uri Previous_page, Uri First_page, Uri Last_page)
        {
            this.Next_page = Next_page;
            this.Previous_page = Previous_page;
            this.First_page = First_page;
            this.Last_page = Last_page;
        }

    }
}