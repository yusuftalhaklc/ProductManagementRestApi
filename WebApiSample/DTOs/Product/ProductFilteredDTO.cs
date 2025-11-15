namespace WebApiSample.DTOs.Product
{
    public class FilteredDto<T>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPage  => (int)Math.Ceiling((double)TotalCount / PageSize);
        public int TotalCount { get; set; }
        public List<T>? Data { get; set; }
    }
}
