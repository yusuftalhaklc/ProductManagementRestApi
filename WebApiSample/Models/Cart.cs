namespace WebApiSample.Models
{
    public class Cart
    {

        // Navigation property
        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    }
}
