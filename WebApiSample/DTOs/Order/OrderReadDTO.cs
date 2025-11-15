using WebApiSample.DTOs.Customer;
using WebApiSample.DTOs.OrderDetail;

namespace WebApiSample.DTOs.Order
{
    public record OrderReadDTO
    {
        public int Id { get; set; }
        public decimal TotalAmount { get; set; }
        public int CustomerId { get; set; }
        public CustomerReadDTO Customer { get; set; }
        public List<OrderDetailReadDTO> OrderDetails { get; set; } = new List<OrderDetailReadDTO>();
        public DateTime CreatedDate { get; set; }
    }
}

