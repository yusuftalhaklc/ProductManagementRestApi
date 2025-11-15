using Microsoft.EntityFrameworkCore;
using WebApiSample.Context;
using WebApiSample.Models;
using WebApiSample.Repositories.Interfaces;

namespace WebApiSample.Repositories
{
    public class EFOrderRepository : Repository<Order>, IOrderRepository
    {
        public EFOrderRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<Order> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public new async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .ToListAsync();
        }
    }
}
