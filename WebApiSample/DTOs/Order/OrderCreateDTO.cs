using WebApiSample.DTOs.OrderDetail;

namespace WebApiSample.DTOs.Order
{
    public record OrderCreateDTO
    {
        public int CustomerId { get; set; }
        public List<OrderDetailCreateDTO> OrderDetails { get; set; } = new List<OrderDetailCreateDTO>();
    }
}

