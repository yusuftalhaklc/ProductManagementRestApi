namespace WebApiSample.Models
{
    public class Order : BaseEntity
    {
        public decimal TotalAmount { get; set; }

        // Navigation property
        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
