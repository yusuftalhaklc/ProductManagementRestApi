namespace WebApiSample.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }

        // Navigation property
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
