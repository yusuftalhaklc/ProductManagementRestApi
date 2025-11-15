namespace WebApiSample.DTOs.Cart
{
    public record CartItemUpdateDTO
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
    }
}

