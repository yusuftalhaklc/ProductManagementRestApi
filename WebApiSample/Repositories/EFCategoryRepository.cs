using WebApiSample.Context;
using WebApiSample.Models;
using WebApiSample.Repositories.Interfaces;

namespace WebApiSample.Repositories
{
    public class EFCategoryRepository : Repository<Category>, ICategoryRepository
    {
        public EFCategoryRepository(AppDbContext context) : base(context)
        {
        }
    }
}
