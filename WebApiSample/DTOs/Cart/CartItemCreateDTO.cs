namespace WebApiSample.DTOs.Cart
{
    public record CartItemCreateDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}

