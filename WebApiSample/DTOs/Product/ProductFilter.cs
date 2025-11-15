namespace WebApiSample.DTOs.Product
{
    public class ProductFilter
    {
        public string? q { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
