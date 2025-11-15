using WebApiSample.Context;
using WebApiSample.Models;
using WebApiSample.Repositories.Interfaces;

namespace WebApiSample.Repositories
{
    public class EFOrderDetailRepository : Repository<OrderDetail>, IOrderDetailRepository
    {
        public EFOrderDetailRepository(AppDbContext context) : base(context)
        {
        }
    }
}
