namespace WebApiSample.DTOs.Customer
{
    public record CustomerCreateDTO
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
    }
}

