namespace WebApiSample.DTOs.Order
{
    public record OrderUpdateDTO
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
    }
}

