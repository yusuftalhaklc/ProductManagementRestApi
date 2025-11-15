namespace WebApiSample.DTOs.Category
{
    public record CategoryReadDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
