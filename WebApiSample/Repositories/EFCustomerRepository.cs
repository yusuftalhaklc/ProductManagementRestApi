using WebApiSample.Context;
using WebApiSample.Models;
using WebApiSample.Repositories.Interfaces;

namespace WebApiSample.Repositories
{
    public class EFCustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public EFCustomerRepository(AppDbContext context) : base(context)
        {
        }
    }
}
