namespace LogisticalApi.Dtos
{
    public record FilterDto
    {
        public string FilterName { get; init; }
        public string Value { get; init; }
    }
}
