
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebApiSample.AutoMappers;
using WebApiSample.Repositories;
using WebApiSample.Repositories.Interfaces;
using WebApiSample.Services;
using WebApiSample.Services.Interfaces;

namespace WebApiSample
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            }
            builder.Services.AddDbContext<Context.AppDbContext>(options =>
            {
                options.UseSqlServer(connectionString)
                       .UseLazyLoadingProxies();
            });

            builder.Services.AddAutoMapper(typeof(CategoryProfile));
            builder.Services.AddAutoMapper(typeof(ProductProfile));
            builder.Services.AddAutoMapper(typeof(CustomerProfile));
            builder.Services.AddAutoMapper(typeof(OrderProfile));
            builder.Services.AddAutoMapper(typeof(OrderDetailProfile));
            builder.Services.AddAutoMapper(typeof(CartProfile));

            builder.Services.AddScoped<ICartRepository, EFCartRepository>();
            builder.Services.AddScoped<IProductRepository, EFProductRepository>();
            builder.Services.AddScoped<IOrderRepository, EFOrderRepository>();
            builder.Services.AddScoped<IOrderDetailRepository, EFOrderDetailRepository>();
            builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();
            builder.Services.AddScoped<ICustomerRepository, EFCustomerRepository>();

            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<ICartService, CartService>();

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
