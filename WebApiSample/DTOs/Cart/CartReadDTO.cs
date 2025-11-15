namespace WebApiSample.DTOs.Cart
{
    public record CartReadDTO
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public List<CartItemDTO> Items { get; set; } = new List<CartItemDTO>();
        public decimal TotalAmount { get; set; }
    }
}

