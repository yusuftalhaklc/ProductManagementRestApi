using Microsoft.EntityFrameworkCore;
using WebApiSample.Config;
using WebApiSample.Models;

namespace WebApiSample.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Product> Products { get; set; }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration( new CartConfig());
            modelBuilder.ApplyConfiguration( new CartItemConfig());
            modelBuilder.ApplyConfiguration( new CategoryConfig());
            modelBuilder.ApplyConfiguration( new CustomerConfig());
            modelBuilder.ApplyConfiguration( new OrderConfig());
            modelBuilder.ApplyConfiguration( new OrderDetailConfig());
            modelBuilder.ApplyConfiguration( new ProductConfig());

        }
    }
}
