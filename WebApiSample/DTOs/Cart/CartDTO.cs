namespace WebApiSample.DTOs.Cart
{
    public record CartDTO
    {
        public int CustomerId { get; set; }
        public List<CartItemDTO> Items { get; set; }
    }

}
