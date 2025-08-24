namespace LogisticalApi.Wrappers
{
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
