namespace LogisticalApi.Dtos.ProductLines
{
    public class ProductLinesDto
    {
         public string Shipment { get; init; }
        public List<ProductDetailDto> PackLineDetail { get; init; }
    }
}
