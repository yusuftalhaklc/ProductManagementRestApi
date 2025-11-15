using WebApiSample.DTOs.Product;

namespace WebApiSample.DTOs.OrderDetail
{
    public record OrderDetailReadDTO
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public ProductReadDTO Product { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

