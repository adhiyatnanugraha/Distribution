namespace LogisticalApi.Wrappers
{
    public class MetaResponse
    {
        public int? Current_page { get; init; }
        public int? Last_page { get; init; }
        public int? Per_page { get; init; }
        public int? Total_page { get; init; }
        public int? Total_Items { get; init; }


        public MetaResponse(int? Current_page, int? Last_page, int? Per_page, int? Total_page, int? Total_items)
        {
            this.Current_page = Current_page;
            this.Last_page = Last_page;
            this.Per_page = Per_page;
            this.Total_page = Total_page;
            this.Total_Items = Total_items;
        }
    }
}
